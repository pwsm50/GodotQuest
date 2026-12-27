# Ssraeshza Temple · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[](#t05011) · [a diseased slave](#t05015) · [an Iksar foreman](#t05016) · [an Iksar slave](#t05017) · [Arch Lich Rhag-Zadune](#t05008) · [ArchTormentor](#t05018) · [CurseCycle](#t05019) · [Elder Glanoxx](#t05012) · [Emperor](#t05020) · [High Priest of Ssraeshza](#t05013) · [PrimeEducator](#t05021) · [Rhag-Mozdezh](#t05009) · [Rhag-Zhezum](#t05010) · [script init](#t05022) · [Warden Mekuzh](#t05014)

## T05011

**** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ssratemple/162007.lua)

NPC candidates 162007

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "ssra", 1000 |
| event\_timer · 8>10 | e.timer == "ssra" → qglobals\["Rhag"\] and qglobals\["Rhag"\] == "1" | unique\_spawn #Rhag\`Mozdezh · 162192, 0, 0, 644, -280, 152, 196 • unique\_spawn #Rhag\`Hilath · 162194, 0, 0, 660, -310, 149.5, 218 • unique\_spawn #Rhag\`Rithal · 162196, 0, 0, 561, -324, 142, 0 • unique\_spawn #Rhag\`Vithil · 162193, 0, 0, 561, -236, 142, 130 • unique\_spawn #Rhag\`Zerath · 162195, 0, 0, 660, -247, 149.5, 165 |
| event\_timer · 8>18 | e.timer == "ssra" → qglobals\["Lich"\] and qglobals\["Lich"\] == "1" | unique\_spawn #Arch\_Lich\_Rhag\`Zadune · 162030, 0, 0, 420, -144, 270.1, 0 • unique\_spawn #Rhag\`Reshkazh · 162498, 0, 0, 449, -163, 268, 224 • unique\_spawn #Rath\`Zihold · 162495, 0, 0, 377, -71, 261, 64 • unique\_spawn #Rath\`Giloth · 162496, 0, 0, 465, -71, 261, 192 • unique\_spawn #Rhag\`Vezozh · 162497, 0, 0, 389, -163, 268, 32 |
| event\_timer · - | — | stop\_timer "ssra" |

## T05015

**a diseased slave** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ssratemple/a_diseased_slave.lua)

NPC candidates 162143

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "cough", math.random(1800000,10800000) |
| event\_timer · 6 | e.timer == "cough" | [L7 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ssratemple/a_diseased_slave.lua#L7) coughs • set\_timer "cough", math.random(1800000,10800000) |

## T05016

**an Iksar foreman** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ssratemple/an_Iksar_foreman.lua)

NPC candidates 162134

**Inputs** · glanoxx sent me / weakness / tainted metal

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("glanoxx sent me") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ssratemple/an_Iksar_foreman.lua#L3) Elder, Glanoxx, Nothing, Sometimes, discovered, advantage, claiming, fanatics, thoughts · directions, question |
| event\_say · 4 | e.message:findi("weakness") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ssratemple/an_Iksar_foreman.lua#L5) Shhh, Taskmasters, carefully, convinced, destroyed, purifying, master's |
| event\_say · 6 | e.message:findi("tainted metal") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ssratemple/an_Iksar_foreman.lua#L7) Forge, instrument, corrupted, downfall, masters, weapons |

## T05017

**an Iksar slave** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ssratemple/an_Iksar_slave.lua)

NPC candidates 162000, 162140, 162484

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_waypoint\_arrive · 2 | e.wp == 4 | SetAppearance 1 |
| event\_say · 8 | e.message:findi("hail") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ssratemple/an_Iksar_slave.lua#L9) Salutations, meet, nice · variable |

## T05008

**Arch Lich Rhag-Zadune** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ssratemple/%23Arch_Lich_Rhag-Zadune.lua)

NPC candidates 162244

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | delete\_global "Lich" |

## T05018

**ArchTormentor** · dialogue, encounter · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ssratemple/encounters/ArchTormentor.lua)

NPC candidates 162165

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| ZheszLecture · - | — | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ssratemple/encounters/ArchTormentor.lua#L5) Emperor |
| ZheszLecture · - | — | call\_iksar\_bow call\_iksar\_bow |
| ZheszLecture · - | — | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ssratemple/encounters/ArchTormentor.lua#L9) Emperor, created, filth |
| ZheszLecture · - | — | call\_iksar\_bow call\_iksar\_bow |
| ZheszLecture · - | — | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ssratemple/encounters/ArchTormentor.lua#L13) Emperor, better, filth, value |
| ZheszLecture · - | — | call\_iksar\_bow call\_iksar\_bow |
| ZheszLecture · - | — | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ssratemple/encounters/ArchTormentor.lua#L17) Yet, Emperor, alive, keeps |
| ZheszLecture · - | — | call\_iksar\_bow call\_iksar\_bow |
| call\_iksar\_bow · 27>29>31 | npc\_list ~= nil → include\_npc\_list\[npc.NPCTypeID\] ~= nil → npc.valid | DoAnim 36 |
| ZheszSpawn · - | — | set\_timer "start", 144000 |
| ZheszSpawn · - | — | set\_timer "Zhesz\_hb", 36000 |
| event\_encounter\_load · - | — | register\_npc\_event "ArchTormentor" Event.timer 162165 ZheszHeartbeat |
| event\_encounter\_load · - | — | register\_npc\_event "ArchTormentor" Event.spawn 162165 ZheszSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "ArchTormentor" Event.combat 162165 ZheszCombat |

## T05019

**CurseCycle** · dialogue, quest lead, encounter · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ssratemple/encounters/CurseCycle.lua)

NPC candidates 162210, 162012, 162021, 162013, 162060, 162024, 162011, 162059, 162023, 162258, 162089, 162266, 162037, 162038, 162039, 162040, 162042

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| SsrakezhSpawn · - | — | set\_timer "SpawnSsrakezh", 1000 |
| SsrakezhTimer · 8 | e.timer == "SpawnSsrakezh" | stop\_timer "SpawnSsrakezh" • unique\_spawn #Rhozth\_Ssrakezh · 162258, 0, 0, -211, 131, -183, 134 |
| KavamezhDeath · 15>16 | eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162210) → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162021) and eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162013) and eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162060) and eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162024) and eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162011) and eq.get\_entity\_list():IsMobSpawnedBy | signal EventInit · 162266, 1 |
| KavamezhDeath · 15>27 | eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162210) → not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162021) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162013) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162060) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162024) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162011) and not eq.get\_enti | signal EventInit · 162266, 2 |
| KeuzozhDeath · 43>44 | eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162210) → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162012) and eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162013) and eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162060) and eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162024) and eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162011) and eq.get\_entity\_list():IsMobSpawnedBy | signal EventInit · 162266, 1 |
| KeuzozhDeath · 43>55 | eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162210) → not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162012) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162013) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162060) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162024) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162011) and not eq.get\_enti | signal EventInit · 162266, 2 |
| MikazhaDeath · 71>72 | eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162210) → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162012) and eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162021) and eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162060) and eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162024) and eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162011) and eq.get\_entity\_list():IsMobSpawnedBy | signal EventInit · 162266, 1 |
| MikazhaDeath · 71>83 | eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162210) → not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162012) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162021) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162060) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162024) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162011) and not eq.get\_enti | signal EventInit · 162266, 2 |
| RevanDeath · 99>100 | eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162210) → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162012) and eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162021) and eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162013) and eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162024) and eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162011) and eq.get\_entity\_list():IsMobSpawnedBy | signal EventInit · 162266, 1 |
| RevanDeath · 99>111 | eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162210) → not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162012) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162021) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162013) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162024) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162011) and not eq.get\_enti | signal EventInit · 162266, 2 |
| VezhkahDeath · 127>128 | eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162210) → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162012) and eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162021) and eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162013) and eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162060) and eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162011) and eq.get\_entity\_list():IsMobSpawnedBy | signal EventInit · 162266, 1 |
| VezhkahDeath · 127>139 | eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162210) → not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162012) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162021) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162013) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162060) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162011) and not eq.get\_enti | signal EventInit · 162266, 2 |
| ZerumazDeath · 155>156 | eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162210) → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162012) and eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162021) and eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162013) and eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162060) and eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162024) and eq.get\_entity\_list():IsMobSpawnedBy | signal EventInit · 162266, 1 |
| ZerumazDeath · 155>167 | eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162210) → not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162012) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162021) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162013) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162060) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162024) and not eq.get\_enti | signal EventInit · 162266, 2 |
| ZheDeath · 183>184 | eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162210) → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162012) and eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162021) and eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162013) and eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162060) and eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162024) and eq.get\_entity\_list():IsMobSpawnedBy | signal EventInit · 162266, 1 |
| ZheDeath · 183>195 | eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162210) → not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162012) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162021) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162013) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162060) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162024) and not eq.get\_enti | signal EventInit · 162266, 2 |
| WardenDeath · 211>212 | eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162210) → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162012) and eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162021) and eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162013) and eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162060) and eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162024) and eq.get\_entity\_list():IsMobSpawnedBy | signal EventInit · 162266, 1 |
| WardenDeath · 211>223 | eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162210) → not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162012) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162021) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162013) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162060) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162024) and not eq.get\_enti | signal EventInit · 162266, 2 |
| SsrakezhDeath · 239>240 | eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162210) → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162012) and eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162021) and eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162013) and eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162060) and eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162024) and eq.get\_entity\_list():IsMobSpawnedBy | signal EventInit · 162266, 1 |
| SsrakezhDeath · 239>251 | eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162210) → not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162012) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162021) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162013) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162060) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162024) and not eq.get\_enti | signal EventInit · 162266, 2 |
| SsrakezhDeath · 239 | eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162210) | signal EventInit · 162266, 3 |
| SsravizhDeath · 268>269 | eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162210) → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162012) and eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162021) and eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162013) and eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162060) and eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162024) and eq.get\_entity\_list():IsMobSpawnedBy | signal EventInit · 162266, 1 |
| SsravizhDeath · 268>280 | eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162210) → not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162012) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162021) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162013) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162060) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162024) and not eq.get\_enti | signal EventInit · 162266, 2 |
| EventSignal · 296 | e.signal == 1 | set\_timer "eventstart", 3600000 |
| EventSignal · 299>300 | e.signal == 2 → StartEvent == 1 | set\_timer "spawnGlyph", 46000 |
| EventSignal · 303 | e.signal == 3 | set\_timer "SpawnSsrakezh", 7200000 |
| EventSignal · 305 | e.signal == 4 | stop\_timer "SpawnSsrakezh" |
| EventTimer · 311 | e.timer == "eventstart" | stop\_timer "eventstart" |
| EventTimer · 314 | e.timer == "spawnGlyph" | [L316 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ssratemple/encounters/CurseCycle.lua#L316) burning, temple, decay, fills, halls • stop\_timer "spawnGlyph" |
| EventTimer · 314>317 | e.timer == "spawnGlyph" → eq.get\_qglobals().glyphed\_dead ~= nil | unique\_spawn #a\_rune\_covered\_serpent · 162038, 0, 0, -51, -9, -218, 63 |
| EventTimer · 314>319 | e.timer == "spawnGlyph" → otherwise | unique\_spawn #a\_glyph\_covered\_serpent · 162037, 0, 0, -51, -9, -218, 63 |
| EventTimer · 322 | e.timer == "SpawnSsrakezh" | stop\_timer "SpawnSsrakezh" • unique\_spawn #Rhozth\_Ssrakezh · 162258, 0, 0, -211, 131, -183, 134 |
| GlyphSpawn · - | — | set\_timer "depop", 1800000 |
| GlyphTimer · 333 | e.timer == "depop" | depop |
| GlyphDeath · - | — | set\_global "glyphed\_dead", "1", 3, "D5" |
| GlyphDeath · 350 | eq.get\_qglobals().exiled\_dead ~= nil | unique\_spawn #Vyzh\`dra\_the\_Banished · 162040, 0, 0, -51, -9, -218, 63 |
| GlyphDeath · 352 | otherwise | unique\_spawn #Vyzh\`dra\_the\_Exiled · 162039, 0, 0, -51, -9, -218, 63 |
| RuneSpawn · - | — | set\_timer "depop", 1800000 |
| RuneTimer · 362 | e.timer == "depop" | depop |
| RuneDeath · 378 | eq.get\_qglobals().exiled\_dead ~= nil | unique\_spawn #Vyzh\`dra\_the\_Banished · 162040, 0, 0, -51, -9, -218, 63 |
| RuneDeath · 380 | otherwise | unique\_spawn #Vyzh\`dra\_the\_Exiled · 162039, 0, 0, -51, -9, -218, 63 |
| ExileSpawn · - | — | set\_timer "depop", 1500000 |
| ExileTimer · 390 | e.timer == "depop" | depop |
| ExileDeath · - | — | set\_global "exiled\_dead", "1", 3, "D5" |
| ExileDeath · - | — | unique\_spawn #Vyzh\`dra\_the\_Cursed · 162042, 0, 0, -51, -9, -218, 63 |
| BanishSpawn · - | — | set\_timer "depop", 1500000 |
| BanishTimer · 415 | e.timer == "depop" | depop |
| BanishDeath · - | — | unique\_spawn #Vyzh\`dra\_the\_Cursed · 162042, 0, 0, -51, -9, -218, 63 |
| CurseSpawn · - | — | set\_timer "depop", 1200000 |
| CurseTimer · 439 | e.timer == "depop" | depop |
| CurseDeath · - | — | delete\_global "glyphed\_dead" |
| CurseDeath · - | — | delete\_global "exiled\_dead" |
| CurseDeath · - | — | signal EventInit · 162266, 4 |
| CurseDeath · - | — | depop\_with\_timer 162210 |
| event\_encounter\_load · - | — | register\_npc\_event "CurseCycle" Event.spawn 162210 SsrakezhSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "CurseCycle" Event.timer 162210 SsrakezhTimer |
| event\_encounter\_load · - | — | register\_npc\_event "CurseCycle" Event.death 162012 KavamezhDeath |
| event\_encounter\_load · - | — | register\_npc\_event "CurseCycle" Event.death 162021 KeuzozhDeath |
| event\_encounter\_load · - | — | register\_npc\_event "CurseCycle" Event.death 162013 MikazhaDeath |
| event\_encounter\_load · - | — | register\_npc\_event "CurseCycle" Event.death 162060 RevanDeath |
| event\_encounter\_load · - | — | register\_npc\_event "CurseCycle" Event.death 162024 VezhkahDeath |
| event\_encounter\_load · - | — | register\_npc\_event "CurseCycle" Event.death 162011 ZerumazDeath |
| event\_encounter\_load · - | — | register\_npc\_event "CurseCycle" Event.death 162059 ZheDeath |
| event\_encounter\_load · - | — | register\_npc\_event "CurseCycle" Event.death 162023 WardenDeath |
| event\_encounter\_load · - | — | register\_npc\_event "CurseCycle" Event.death 162258 SsrakezhDeath |
| event\_encounter\_load · - | — | register\_npc\_event "CurseCycle" Event.death 162089 SsravizhDeath |
| event\_encounter\_load · - | — | register\_npc\_event "CurseCycle" Event.signal 162266 EventSignal |
| event\_encounter\_load · - | — | register\_npc\_event "CurseCycle" Event.timer 162266 EventTimer |
| event\_encounter\_load · - | — | register\_npc\_event "CurseCycle" Event.spawn 162037 GlyphSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "CurseCycle" Event.timer 162037 GlyphTimer |
| event\_encounter\_load · - | — | register\_npc\_event "CurseCycle" Event.combat 162037 GlyphCombat |
| event\_encounter\_load · - | — | register\_npc\_event "CurseCycle" Event.death 162037 GlyphDeath |
| event\_encounter\_load · - | — | register\_npc\_event "CurseCycle" Event.spawn 162038 RuneSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "CurseCycle" Event.timer 162038 RuneTimer |
| event\_encounter\_load · - | — | register\_npc\_event "CurseCycle" Event.combat 162038 RuneCombat |
| event\_encounter\_load · - | — | register\_npc\_event "CurseCycle" Event.death 162038 RuneDeath |
| event\_encounter\_load · - | — | register\_npc\_event "CurseCycle" Event.spawn 162039 ExileSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "CurseCycle" Event.timer 162039 ExileTimer |
| event\_encounter\_load · - | — | register\_npc\_event "CurseCycle" Event.combat 162039 ExileCombat |
| event\_encounter\_load · - | — | register\_npc\_event "CurseCycle" Event.death 162039 ExileDeath |
| event\_encounter\_load · - | — | register\_npc\_event "CurseCycle" Event.spawn 162040 BanishSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "CurseCycle" Event.timer 162040 BanishTimer |
| event\_encounter\_load · - | — | register\_npc\_event "CurseCycle" Event.combat 162040 BanishCombat |
| event\_encounter\_load · - | — | register\_npc\_event "CurseCycle" Event.death 162040 BanishDeath |
| event\_encounter\_load · - | — | register\_npc\_event "CurseCycle" Event.spawn 162042 CurseSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "CurseCycle" Event.timer 162042 CurseTimer |
| event\_encounter\_load · - | — | register\_npc\_event "CurseCycle" Event.combat 162042 CurseCombat |
| event\_encounter\_load · - | — | register\_npc\_event "CurseCycle" Event.death 162042 CurseDeath |

## T05012

**Elder Glanoxx** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ssratemple/Elder_Glanoxx.lua)

NPC candidates 162144

**Inputs** · hail / release / crusaders of prophecy / secret of the key

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ssratemple/Elder_Glanoxx.lua#L3) motions, moment, drink, looks, he's |
| event\_say · 4 | e.message:findi("release") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ssratemple/Elder_Glanoxx.lua#L5) Emperor, blasphemy, creatures, crusaders, destroyed, knowledge · standing, question |
| event\_say · 6 | e.message:findi("crusaders of prophecy") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ssratemple/Elder_Glanoxx.lua#L7) creatures, knowledge, furnaces, prophecy, sickness · hunt, directions |
| event\_say · 8 | e.message:findi("secret of the key") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ssratemple/Elder_Glanoxx.lua#L9) Seek, Idol, Zazuzh, Ring, Zeruzsh, Emperor's, Taskmasters, Place, Ssreashzian, Insignia, components, successful, specially, function · directions |
| event\_trade · 16 | Water Flask #13006 | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ssratemple/Elder_Glanoxx.lua#L17) release · question |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T05020

**Emperor** · dialogue, encounter · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ssratemple/encounters/Emperor.lua)

NPC candidates 162054, 162493, 162189, 162065, 162491, 162494, 162478

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| GovernorTimer · 35 | e.timer == "despawntraps" | stop\_timer "traps" • depop\_all TRAP\_TYPE |
| GovernorTimer · 40 | e.timer == "twitchesemote" | [L43 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ssratemple/encounters/Emperor.lua#L43) Emperor, destruction, twitches, weakened, appears, golem • stop\_timer "twitchesemote" • set\_timer "spawnemp", 120000 |
| GovernorTimer · 45 | e.timer == "spawnemp" | stop\_timer "spawnemp" |
| GovernorTimer · 45>48>51 | e.timer == "spawnemp" → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(FAKE\_EMP\_TYPE) → fake and fake.valid | spawn2 Emperor\_Ssraeshza\_ · REAL\_EMP\_TYPE, 0, 0, fake.X, fake.Y, fake.Z, fake.Heading |
| GovernorTimer · 45>48 | e.timer == "spawnemp" → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(FAKE\_EMP\_TYPE) | Depop true |
| ActivateTraps · 79 | not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(TRAP\_TYPE) | spawn2 Ssraezsha · TRAP\_TYPE, 0, 0, 691, -287, 402, 0 • spawn2 Ssraezsha · TRAP\_TYPE, 0, 0, 690, -354, 402, 0 • spawn2 Ssraezsha · TRAP\_TYPE, 0, 0, 626, -355, 402, 0 • spawn2 Ssraezsha · TRAP\_TYPE, 0, 0, 629, -292, 402, 0 |
| BloodAggro · 94 | e.joined | ActivateTraps ActivateTraps |
| BloodAggro · 96 | otherwise | set\_timer "despawntraps", 2880000, eq.get\_entity\_list():GetMobByNpcTypeID(GOVERNOR\_TYPE) |
| BloodDeath · - | — | set\_timer "twitchesemote", t \* 1000, eq.get\_entity\_list():GetMobByNpcTypeID(GOVERNOR\_TYPE) |
| BloodDeath · - | — | set\_timer "despawntraps", 2880000, eq.get\_entity\_list():GetMobByNpcTypeID(GOVERNOR\_TYPE) |
| BloodDeath · - | — | spawn\_condition "ssratemple", 1, 0 |
| BloodDeath · - | — | spawn\_condition "ssratemple", 2, 1 |
| FakeEmpSpawn · - | — | spawn\_condition "ssratemple", 1, 1 |
| FakeEmpSpawn · - | — | spawn\_condition "ssratemple", 2, 0 |
| FakeEmpSpawn · 125 | eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(GOLEM\_TYPE) | Depop true |
| EmpDeath · - | — | spawn2 A\_shissar\_wraith · WRAITH\_TYPE, 0, 0, 877, -326, 408, 192 |
| EmpDeath · - | — | spawn2 A\_shissar\_wraith · WRAITH\_TYPE, 0, 0, 953, -293, 404, 176 |
| EmpDeath · - | — | spawn2 A\_shissar\_wraith · WRAITH\_TYPE, 0, 0, 953, -356, 404, 203 |
| EmpDeath · - | — | spawn2 A\_shissar\_wraith · WRAITH\_TYPE, 0, 0, 773, -360, 403, 52 |
| EmpDeath · - | — | spawn2 A\_shissar\_wraith · WRAITH\_TYPE, 0, 0, 770, -289, 403, 72 |
| EmpDeath · 139 | eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(FAKE\_EMP\_TYPE) | Depop true |
| EmpTimer · 159>161 | e.timer == "sploitcheck" → NPC.Z \< 400 or NPC.Y \> -180 or NPC.Y \< -468 | depop |
| EmpTimer · 159>171>175>177 | e.timer == "sploitcheck" → emp and emp.valid and emp:IsEngaged() and npcList → npc.valid and ROOM\_GUARDS\[npc.NPCTypeID\] → not npc:IsEngaged() | AddToHateList emp.HateTop |
| EmpTimer · 184 | e.timer == "depop" | depop |
| TrapCombat · 193 | e.joined and not cursed | set\_timer "blood", 240000 • set\_timer "curse", 1113000 |
| TrapTimer · 202 | e.timer == "curse" | stop\_timer "curse" |
| TrapTimer · 202>205 | e.timer == "curse" → NPC:IsEngaged() | [L206 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ssratemple/encounters/Emperor.lua#L206) Something, anymore, isn't, tells, room, safe • set\_timer "curse2", 312000 |
| TrapTimer · 210 | e.timer == "curse2" | stop\_timer "curse2" • depop\_with\_timer |
| TrapTimer · 210>213 | e.timer == "curse2" → NPC:IsEngaged() | [L214 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ssratemple/encounters/Emperor.lua#L214) hissing, echos, ears • CastSpell 2069, NPC.ID, 0, 1 |
| TrapTimer · 219 | e.timer == "blood" | [L221 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ssratemple/encounters/Emperor.lua#L221) splatter, colored, notice, blood, floor · conflict • stop\_timer "blood" |
| event\_encounter\_load · - | — | register\_npc\_event "Emperor" Event.timer GOVERNOR\_TYPE GovernorTimer |
| event\_encounter\_load · - | — | register\_npc\_event "Emperor" Event.combat GOLEM\_TYPE BloodAggro |
| event\_encounter\_load · - | — | register\_npc\_event "Emperor" Event.death GOLEM\_TYPE BloodDeath |
| event\_encounter\_load · - | — | register\_npc\_event "Emperor" Event.combat BLOOD\_TYPE BloodAggro |
| event\_encounter\_load · - | — | register\_npc\_event "Emperor" Event.death BLOOD\_TYPE BloodDeath |
| event\_encounter\_load · - | — | register\_npc\_event "Emperor" Event.spawn FAKE\_EMP\_TYPE FakeEmpSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "Emperor" Event.death REAL\_EMP\_TYPE EmpDeath |
| event\_encounter\_load · - | — | register\_npc\_event "Emperor" Event.spawn REAL\_EMP\_TYPE callback |
| callback 237 · - | — | set\_timer "sploitcheck", 5000 |
| callback 237 · - | — | set\_timer "depop", 2700000 |
| event\_encounter\_load · - | — | register\_npc\_event "Emperor" Event.timer REAL\_EMP\_TYPE EmpTimer |
| event\_encounter\_load · - | — | register\_npc\_event "Emperor" Event.combat REAL\_EMP\_TYPE DepopCombat |
| event\_encounter\_load · - | — | register\_npc\_event "Emperor" Event.combat WRAITH\_TYPE DepopCombat |
| event\_encounter\_load · - | — | register\_npc\_event "Emperor" Event.spawn WRAITH\_TYPE callback |
| callback 245 · - | — | set\_timer "depop", 2700000 |
| event\_encounter\_load · - | — | register\_npc\_event "Emperor" Event.timer WRAITH\_TYPE callback |
| callback 248 · - | — | depop |
| event\_encounter\_load · - | — | register\_npc\_event "Emperor" Event.combat CURSE\_TRAP\_TYPE TrapCombat |
| event\_encounter\_load · - | — | register\_npc\_event "Emperor" Event.timer CURSE\_TRAP\_TYPE TrapTimer |
| event\_encounter\_load · - | — | register\_npc\_event "Emperor" Event.spawn CURSE\_TRAP\_TYPE callback |

## T05013

**High Priest of Ssraeshza** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ssratemple/High_Priest_of_Ssraeshza.lua)

NPC candidates 162076

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 6 | e.joined | set\_timer "check", 10000 |
| event\_combat · 8 | otherwise | stop\_timer "check" |
| event\_timer · 14>21 | e.timer == "check" → npc and npc.valid and npc.Z \< 240 | CastSpell 3230, npc.ID |

## T05021

**PrimeEducator** · dialogue, encounter · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ssratemple/encounters/PrimeEducator.lua)

NPC candidates 162179

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| GhozikLecture · - | — | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ssratemple/encounters/PrimeEducator.lua#L5) Emperor |
| GhozikLecture · - | — | IksarShoutBow IksarShoutBow |
| GhozikLecture · - | — | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ssratemple/encounters/PrimeEducator.lua#L9) Emperor, created, filth |
| GhozikLecture · - | — | IksarShoutBow IksarShoutBow |
| GhozikLecture · - | — | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ssratemple/encounters/PrimeEducator.lua#L13) Emperor, better, filth, value |
| GhozikLecture · - | — | IksarShoutBow IksarShoutBow |
| GhozikLecture · - | — | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ssratemple/encounters/PrimeEducator.lua#L17) Yet, Emperor, alive, keeps |
| GhozikLecture · - | — | IksarShoutBow IksarShoutBow |
| IksarShoutBow · - | — | [L22 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ssratemple/encounters/PrimeEducator.lua#L22) praises, unison, filth, shout, lord |
| IksarShoutBow · - | — | call\_iksar\_bow call\_iksar\_bow |
| call\_iksar\_bow · 32>34>36 | npc\_list ~= nil → include\_npc\_list\[npc.NPCTypeID\] ~= nil → npc.valid | DoAnim 36 |
| GhozikSpawn · - | — | set\_timer "start", 146000 |
| GhozikSpawn · - | — | set\_timer "Ghozik\_hb", 36000 |
| event\_encounter\_load · - | — | register\_npc\_event "PrimeEducator" Event.timer 162179 GhozikHeartbeat |
| event\_encounter\_load · - | — | register\_npc\_event "PrimeEducator" Event.spawn 162179 GhozikSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "PrimeEducator" Event.combat 162179 GhozikCombat |

## T05009

**Rhag-Mozdezh** · quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ssratemple/%23Rhag-Mozdezh.lua)

NPC candidates 162264

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | delete\_global "Rhag" |
| event\_death\_complete · - | — | set\_global "Lich", "1", 7, "F" |
| event\_death\_complete · - | — | unique\_spawn #Arch\_Lich\_Rhag\`Zadune · 162030, 0, 0, 420, -144, 270.1, 0 |
| event\_death\_complete · - | — | unique\_spawn #Rhag\`Reshkazh · 162498, 0, 0, 449, -163, 268, 224 |
| event\_death\_complete · - | — | unique\_spawn #Rath\`Zihold · 162495, 0, 0, 377, -71, 261, 64 |
| event\_death\_complete · - | — | unique\_spawn #Rath\`Giloth · 162496, 0, 0, 465, -71, 261, 192 |
| event\_death\_complete · - | — | unique\_spawn #Rhag\`Vezozh · 162497, 0, 0, 389, -163, 268, 32 |

## T05010

**Rhag-Zhezum** · quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ssratemple/%23Rhag-Zhezum.lua)

NPC candidates 162178, 162241

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | set\_global "Rhag", "1", 7, "F" |
| event\_death\_complete · - | — | unique\_spawn #Rhag\`Mozdezh · 162192, 0, 0, 644, -280, 152, 196 |
| event\_death\_complete · - | — | unique\_spawn #Rhag\`Hilath · 162194, 0, 0, 660, -310, 149.5, 218 |
| event\_death\_complete · - | — | unique\_spawn #Rhag\`Rithal · 162196, 0, 0, 561, -324, 142, 0 |
| event\_death\_complete · - | — | unique\_spawn #Rhag\`Vithil · 162193, 0, 0, 561, -236, 142, 130 |
| event\_death\_complete · - | — | unique\_spawn #Rhag\`Zerath · 162195, 0, 0, 660, -247, 149.5, 165 |

## T05022

**script init** · shared · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ssratemple/script_init.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | load\_encounter "PrimeEducator" |
| file · - | — | load\_encounter "ArchTormentor" |
| file · - | — | load\_encounter "CurseCycle" |
| file · - | — | load\_encounter "Emperor" |

## T05014

**Warden Mekuzh** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ssratemple/Warden_Mekuzh.lua)

NPC candidates 162023

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_waypoint\_arrive · 2 | e.wp \> 1 | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/ssratemple/Warden_Mekuzh.lua#L3) spreads, suppose, hisses, hood, sees · question |

