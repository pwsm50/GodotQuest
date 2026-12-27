# dranik · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a Dragorn Protector](#i01165) · [a Dragorn Protector](#i01166) · [a Minion of Lhranc](#i01163) · [a pensive Dragorn](#i01174) · [a shadowed assassin](#i01164) · [a sympathetic Dragorn](#i01175) · [Arlagai the Defiler](#i01146) · [Bloated Girplan](#i01147) · [Daignal the Revered](#i01148) · [Discord Fluctuation](#i01149) · [Discordling Dark Animist](#i01150) · [earthshaker trap](#i01176) · [Erana Farrel](#i01151) · [Filligno the Slayer](#i01152) · [Gornogg the Awful](#i01153) · [Grand Historian Rygua](#i01168) · [Grithyank Avlonnon](#i01169) · [Jurrock](#i01170) · [Krekk Brimblade](#i01171) · [kyv controller](#i01177) · [Kyv Sharpshooter Jaeth](#i01154) · [Kyv Sharpshooter Mihl](#i01155) · [Kyv Sharpshooter Nass](#i01156) · [Lhranc](#i01157) · [Lirah the Bridgekeeper](#i01172) · [Murkglider Breeder](#i01158) · [Natvil](#i01173) · [player](#i01178) · [Rargari the Destroyer](#i01159) · [script init](#i01179) · [Souldrainer](#i01160) · [sverins trap](#i01180) · [Ukun Fleshhunter](#i01161) · [Wren Simsy](#i01162) · [Zun\`Muram Volklana](#i01167)

## I01165

**a Dragorn Protector** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dranik/336011.lua)

NPC candidates 336011

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | signal Lirah\_the\_Bridgekeeper · 336153, 1 |

## I01166

**a Dragorn Protector** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dranik/336129.lua)

NPC candidates 336129

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | signal Lirah\_the\_Bridgekeeper · 336153, 2 |

## I01163

**a Minion of Lhranc** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dranik/%2523a_Minion_of_Lhranc.lua)

NPC candidates 336251

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | signal #Filligno\_the\_Slayer · 336098, 1 |

## I01174

**a pensive Dragorn** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dranik/a_pensive_Dragorn.lua)

NPC candidates 336059

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 2 | not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(336059) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(336060) and eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(336061) | signal Tiorpat\_Tornwing · 336061, 1 |

## I01164

**a shadowed assassin** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dranik/%2523a_shadowed_assassin.lua)

NPC candidates 336255

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 #a\_shadowed\_assassin · 336255, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## I01175

**a sympathetic Dragorn** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dranik/a_sympathetic_Dragorn.lua)

NPC candidates 336060

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 2 | not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(336059) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(336060) and eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(336061) | signal Tiorpat\_Tornwing · 336061, 1 |

## I01146

**Arlagai the Defiler** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dranik/%2523Arlagai_the_Defiler.lua)

NPC candidates 336242

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "tether", 2000 |
| event\_timer · 6 | NPC:CalculateDistance(NPC.SpawnPointX, NPC.SpawnPointY, NPC.SpawnPointZ) \>200 | SetHP NPC.MaxHP • CastSpell 3791, NPC.ID |

## I01147

**Bloated Girplan** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dranik/%2523Bloated_Girplan.lua)

NPC candidates 336143

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | set\_timer "rain", math.random(3,60) \* 1000 • set\_timer "breath", math.random(3,45) \* 1000 • set\_timer "pres", math.random(3,30) \* 1000 |
| event\_combat · 6 | otherwise | stop\_timer "rain" • stop\_timer "breath" • stop\_timer "pres" |
| event\_timer · 14 | e.timer=="rain" | CastSpell 3764, NPC.Target.ID • set\_timer "rain", 60 \* 1000 |
| event\_timer · 17 | e.timer=="breath" | CastSpell 6112, NPC.Target.ID • set\_timer "breath", 60 \* 1000 |
| event\_timer · 20 | e.timer=="pres" | CastSpell 6113, NPC.Target.ID • set\_timer "pres", 120 \* 1000 |

## I01148

**Daignal the Revered** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dranik/%2523Daignal_the_Revered.lua)

NPC candidates 336063

**Inputs** · hail / crime / martyr / bloodshed / kill

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 11 | event\_started==1 | [L12 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dranik/%2523Daignal_the_Revered.lua#L12) War, Turmoil, Don't, inevitable, struggling, thousands, valiantly, constant · gratitude • depop\_with\_timer |
| event\_say · 15 | e.message:findi("hail") | [L16 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dranik/%2523Daignal_the_Revered.lua#L16) \[one crime\] · Don't, repercussions, comfortable, nonetheless, aggressive, captivity · greeting, question · variable • [L16 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dranik/%2523Daignal_the_Revered.lua#L16) crime |
| event\_say · 17 | e.message:findi("crime") | [L18 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dranik/%2523Daignal_the_Revered.lua#L18) \[into a martyr\] · Simply, Daignal, Dragorn, Mata, Muram, catastrophic, generating, reputation, bloodshed, including · hunt, question · variable • [L18 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dranik/%2523Daignal_the_Revered.lua#L18) martyr |
| event\_say · 19 | e.message:findi("martyr") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dranik/%2523Daignal_the_Revered.lua#L20) \[no one wants needless bloodshed\] · Were, Muramites, Total, retribution, bloodshed, needless, anyone, fierce · variable • [L20 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dranik/%2523Daignal_the_Revered.lua#L20) bloodshed, needless, wants |
| event\_say · 21 | e.message:findi("bloodshed") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dranik/%2523Daignal_the_Revered.lua#L22) Precisely, bloodshed, needless, person, wishes, sane |
| event\_say · 23>24 | e.message:findi("kill") → qglobals\["Fatestealer"\] == "3" and qglobals\["rogue\_epic\_keetra"\] == "1" and qglobals\["rogue\_epic\_lairyn"\] == "1" and qglobals\["rogue\_epic\_larithim"\] == "1" and qglobals\["rogue\_epic\_durgin"\] == "1" | spawn2 #Wren\_Simsy · 336253, 0, 0, 694, 828.2, 145.2, 240 |
| event\_say · 23>27 | e.message:findi("kill") → otherwise | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dranik/%2523Daignal_the_Revered.lua#L28) jibberish, speaking, proof · question |
| event\_signal · 34 | e.signal==1 | [L35 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dranik/%2523Daignal_the_Revered.lua#L35) cries, pain • SetAppearance 3 |

## I01149

**Discord Fluctuation** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dranik/%2523Discord_Fluctuation.lua)

NPC candidates 336254

**Inputs** · Sanait Sanaiij Tsulum

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'delay', 1000 |
| event\_timer · - | — | stop\_timer 'delay' |
| event\_timer · - | — | set\_proximity NPC.X-30, NPC.X+30, NPC.Y-30, NPC.Y+30, -999999, 999999, true |
| event\_proximity\_say · 12>14 | e.message:findi("Sanait Sanaiij Tsulum") and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(336242) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(336243) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(336244) → qglobals\["necro\_epic"\] == "5" | [L15 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dranik/%2523Discord_Fluctuation.lua#L15) Three, horrendous, creatures, blinding, implodes, appear • spawn2 #Rargari\_the\_Destroyer · 336244, 0, 0, 152, 2362.5, 118.5, 200 • spawn2 #Gornogg\_the\_Awful · 336243, 0, 0, 158, 2381.5, 118.5, 200 • spawn2 #Arlagai\_the\_Defiler · 336242, 0, 0, 132, 2362.5, 118.5, 200 • depop\_with\_timer |

## I01150

**Discordling Dark Animist** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dranik/%2523Discordling_Dark_Animist.lua)

NPC candidates 303094, 336126, 301069

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | set\_timer "depop", 1800 \* 1000 • set\_timer "discfeed", 15 \* 1000 • set\_timer "corptor", 8 \* 1000 |
| event\_timer · 10 | e.timer=="depop" | depop |
| event\_timer · 12 | e.timer=="discfeed" | stop\_timer "discfeed" • CastSpell 4748, NPC.Target.ID • set\_timer "discfeed", 45 \* 1000 |
| event\_timer · 16 | e.timer=="corptor" | stop\_timer "corptor" • CastSpell 3954, NPC.Target.ID • set\_timer "corptor", 60 \* 1000 |

## I01176

**earthshaker trap** · dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dranik/earthshaker_trap.lua)

NPC candidates 336252

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity NPC.X - 50, NPC.X + 50, NPC.Y - 50, NPC.Y + 50 |
| event\_enter · 9>11 | player:Class() == "Druid" → qglobals\["druid\_epic"\] == "7" and qglobals\["druid\_epic\_dranik"\] == nil and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(336214) | [L12 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dranik/earthshaker_trap.lua#L12) violently, thudding, across, ground, shakes • set\_global "druid\_epic\_dranik", "1", 2, "H2" • set\_timer "druid\_epic\_depop", 30\*60\*1000 • spawn2 #a\_cracked\_earthshaker · 336214, 0, 0, -1591, 536, -40, 202 |
| event\_timer · 21 | e.timer=="ranger\_epic\_depop" | stop\_timer "ranger\_epic\_depop" • depop\_all 336214 |

## I01151

**Erana Farrel** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dranik/%2523Erana_Farrel.lua)

Empty file. No dialogue inferred.

## I01152

**Filligno the Slayer** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dranik/%2523Filligno_the_Slayer.lua)

NPC candidates 336098

**Inputs** · ready \| shadowknight\_epic \| 11

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 8 | e.message:findi("ready") and qglobals\["shadowknight\_epic"\] == "11" | [L9 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dranik/%2523Filligno_the_Slayer.lua#L9) Lhranc's, discordant, amazement, earthly, anchor, energy • [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dranik/%2523Filligno_the_Slayer.lua#L10) Lhranc, Filligno, Trust, Fools, Norrath, Mata, Muram, Attack, Leave, shadowknight, themselves, elaborate, incantion, believes · directions, standing, conflict, question • [L11 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dranik/%2523Filligno_the_Slayer.lua#L11) begins, cower, fear • [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dranik/%2523Filligno_the_Slayer.lua#L12) Don't, blade, isn't, kill · hunt • spawn2 #a\_Minion\_of\_Lhranc · 336251, 0, 0, 1001.5, 2418.5, -25.1, 200 |
| event\_trade · 22 | qglobals\["shadowknight\_epic"\] == "10" and Lhranc's Earthly Anchor #24584 + Globe of Discordant Energy #47100 | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dranik/%2523Filligno_the_Slayer.lua#L23) \[ready ready\] · Gilina, Lhranc, Gilligno, Mata, Muram, reincarnated, summoning, personal, powerful, vendetta · question · variable • [L23 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dranik/%2523Filligno_the_Slayer.lua#L23) ready • set\_global "shadowknight\_epic", "11", 5, "F" |
| event\_trade · 26 | qglobals\["shadowknight\_epic"\] == "11" and ? #55903 + ? #50003 | [L27 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dranik/%2523Filligno_the_Slayer.lua#L27) Filligno, carefully, dissipate, cackling, eternity, powerful • [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dranik/%2523Filligno_the_Slayer.lua#L28) Innoruuk, shadowknights, powerful, blade, gift, most • [L31 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dranik/%2523Filligno_the_Slayer.lua#L31) 10, ability, gained, points • QuestReward ? #48136 · exp 50000 • set\_global "shadowknight\_epic", "12", 5, "F" |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_signal · 38>40 | e.signal == 1 → count == 1 | spawn2 #a\_Minion\_of\_Lhranc · 336251, 0, 0, 987.5, 2407.5, -25.1, 200 • spawn2 #a\_Minion\_of\_Lhranc · 336251, 0, 0, 1021.5, 2431.5, -25.1, 200 |
| event\_signal · 38>43 | e.signal == 1 → count \> 2 | spawn2 #Lhranc · 336250, 0, 0, 1001.5, 2418.5, -25.1, 200 |
| event\_signal · 46 | e.signal == 2 | [L47 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dranik/%2523Filligno_the_Slayer.lua#L47) Hand, Innoruuk's, Voice, shadowknight's, startled, essence, possess, moment · gratitude, question |

## I01153

**Gornogg the Awful** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dranik/%2523Gornogg_the_Awful.lua)

NPC candidates 336243

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "tether", 2000 |
| event\_timer · 6 | NPC:CalculateDistance(NPC.SpawnPointX, NPC.SpawnPointY, NPC.SpawnPointZ) \>200 | SetHP NPC.MaxHP • CastSpell 3791, NPC.ID |

## I01168

**Grand Historian Rygua** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dranik/Grand_Historian_Rygua.lua)

NPC candidates 336096

**Inputs** · hail / catacombs / sewers

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | [L20 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dranik/Grand_Historian_Rygua.lua#L20) Catacombs, Dranik |
| file · - | — | [L41 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dranik/Grand_Historian_Rygua.lua#L41) Sewers, Dranik |
| event\_say · 49 | e.message:findi("hail") | [L50 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dranik/Grand_Historian_Rygua.lua#L50) \[catacombs  /  sewers\] · Grand, Historian, Rygua, catacombs, traveler, history, people, sewers · greeting · variable • [L50 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dranik/Grand_Historian_Rygua.lua#L50) catacombs • [L50 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dranik/Grand_Historian_Rygua.lua#L50) sewers |
| event\_say · 51>52 | e.message:findi("catacombs") → not is\_gm and player.GroupMemberCount \< 3 | [L53 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dranik/Grand_Historian_Rygua.lua#L53) Grand, Historian, Rygua, adventurers, dangerous, better, sorry, area |
| event\_say · 51>58 | e.message:findi("catacombs") → inst\_cata==1 | [L59 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dranik/Grand_Historian_Rygua.lua#L59) Catacombs, Dranik, Dragorn, Marshal, Greshka, High, Enchantress, frightening, creatures, yourself, darkest, explore • [L60 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dranik/Grand_Historian_Rygua.lua#L60) Catacombs, travels, safe · variable |
| event\_say · 51>62 | e.message:findi("catacombs") → inst\_cata==2 | [L63 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dranik/Grand_Historian_Rygua.lua#L63) Catacombs, Dranik, Elite, Overlord, Vijaz, High, Sorceress, Tara, frightening, creatures, yourself, darkest, explore • [L64 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dranik/Grand_Historian_Rygua.lua#L64) Catacombs, travels, safe · variable |
| event\_say · 51>65 | e.message:findi("catacombs") → inst\_cata==3 | [L67 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dranik/Grand_Historian_Rygua.lua#L67) Catacombs, Dranik, Master, Watch, Elite, Pixxt, frightening, creatures, yourself, darkest, explore • [L68 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dranik/Grand_Historian_Rygua.lua#L68) Catacombs, travels, safe · variable |
| event\_say · 75>76 | e.message:findi("sewers") → not is\_gm and player.GroupMemberCount \< 3 | [L77 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dranik/Grand_Historian_Rygua.lua#L77) Grand, Historian, Rygua, adventurers, dangerous, better, sorry, area |
| event\_say · 75>82 | e.message:findi("sewers") → inst\_sewer==1 | [L83 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dranik/Grand_Historian_Rygua.lua#L83) Sewers, Dranik, Beware, Craftsman, Ferinio, Stonefoot, Both, However, adversaries, discordling, powerful, explore, travels · warning |
| event\_say · 75>85 | e.message:findi("sewers") → inst\_sewer==2 | [L86 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dranik/Grand_Historian_Rygua.lua#L86) Sewers, Dranik, Beware, Silania, Janaid, Nightfang, Glider, Both, However, adversaries, powerful, explore, travels, across · warning |
| event\_say · 75>87 | e.message:findi("sewers") → inst\_sewer==3 | [L89 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dranik/Grand_Historian_Rygua.lua#L89) Sewers, Dranik, Beware, Dragorn, Foreman, Ukun, Sentinel, Both, However, adversaries, powerful, explore, travels, across · warning |

## I01169

**Grithyank Avlonnon** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dranik/Grithyank_Avlonnon.lua)

NPC candidates 336097

**Inputs** · hail / enhance my axe / learn

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4>5>6 | qglobals\["berserk\_epic"\] == "9" → e.message:findi("hail") → player:HasItem(20072) | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dranik/Grithyank_Avlonnon.lua#L7) Shadowed, Bronze, Running, Blades, Discordant, successfully, sharpening, carefully, moonstone, outlander · request, question |
| event\_say · 4>5>8 | qglobals\["berserk\_epic"\] == "9" → e.message:findi("hail") → otherwise | [L9 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dranik/Grithyank_Avlonnon.lua#L9) Grithyank, methodically, understand, outlander, pretends, opening · directions, question |
| event\_say · 4>11 | qglobals\["berserk\_epic"\] == "9" → e.message:findi("enhance my axe") | [L12 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dranik/Grithyank_Avlonnon.lua#L12) craftsmanship, interesting, opportunity, components, attention · request, trade, question |
| event\_say · 4>13 | qglobals\["berserk\_epic"\] == "9" → e.message:findi("learn") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dranik/Grithyank_Avlonnon.lua#L14) Chaotic, Steel, Yet, Shadowed, Bronze, Grieg's, End, convenient, eventually, shattering, extremely, flexible · directions |
| event\_trade · 22 | qglobals\["berserk\_epic"\] == "9" and Unhoned Vengeful Taelosian Blood Axe #20072 + Globe of Discordant Energy #47100 | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dranik/Grithyank_Avlonnon.lua#L23) Discordant, Matter, Though, Therefore, Dragorn, Travel, immediately, accomplish, brilliance, disturbing, originally · request, directions • [L26 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dranik/Grithyank_Avlonnon.lua#L26) 10, ability, gained, points • QuestReward ? #18609 · exp 50000 • set\_global "berserk\_epic", "10", 5, "F" |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01170

**Jurrock** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dranik/Jurrock.lua)

Empty file. No dialogue inferred.

## I01171

**Krekk Brimblade** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dranik/Krekk_Brimblade.lua)

NPC candidates 336091

**Inputs** · hail \| warrior\_epic \| 15

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") and qglobals\["warrior\_epic"\] == "15" | AddToHateList player, 1 |
| event\_combat · 16 | e.joined | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dranik/Krekk_Brimblade.lua#L17) Die, hand, weak · conflict |
| event\_trade · 29 | qglobals\["warrior\_epic"\] == "14" and ? #60320 + ? #60306 + ? #60303 | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dranik/Krekk_Brimblade.lua#L30) You've, Brimblade, continue, together, assured, brother, closely • set\_global "warrior\_epic", "15", 5, "F" • AddToHateList player, 1 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01177

**kyv controller** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dranik/kyv_controller.lua)

NPC candidates 336256

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | unique\_spawn #Kyv\_Sharpshooter\_Nass · 336068, 0, 0, 297.36, -621.88, 99.41, 116.5 |
| event\_spawn · - | — | unique\_spawn #Kyv\_Sharpshooter\_Jaeth · 336067, 0, 0, 419.13, -947.84, 101.55, 9.0 |
| event\_spawn · - | — | unique\_spawn #Kyv\_Sharpshooter\_Mihl · 336066, 0, 0, 520.05, -552.84, 99.41, 281.2 |
| event\_signal · 23 | Jaeth and Mihl and Nass | depop\_with\_timer |

## I01154

**Kyv Sharpshooter Jaeth** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dranik/%2523Kyv_Sharpshooter_Jaeth.lua)

NPC candidates 336067

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_next\_hp\_event 45 |
| event\_hp · 11 | e.hp\_event == 45 | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dranik/%2523Kyv_Sharpshooter_Jaeth.lua#L13) boundless, defeat, senses, blind, down · hunt, question |
| event\_combat · 18>21 | e.joined → npc.valid and not npc:IsEngaged() | AddToHateList NPC.HateRandom, 1 |
| event\_combat · 18>25 | e.joined → npc.valid and not npc:IsEngaged() | AddToHateList NPC.HateRandom, 1 |
| event\_death\_complete · - | — | signal kyv\_controller · 336256, 336067 |

## I01155

**Kyv Sharpshooter Mihl** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dranik/%2523Kyv_Sharpshooter_Mihl.lua)

NPC candidates 336066

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_next\_hp\_event 45 |
| event\_hp · 10 | e.hp\_event == 45 | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dranik/%2523Kyv_Sharpshooter_Mihl.lua#L12) boundless, defeat, senses, blind, down · hunt, question |
| event\_combat · 17>20 | e.joined → npc.valid and not npc:IsEngaged() | AddToHateList NPC.HateRandom, 1 |
| event\_combat · 17>24 | e.joined → npc.valid and not npc:IsEngaged() | AddToHateList NPC.HateRandom, 1 |
| event\_death\_complete · - | — | signal kyv\_controller · 336256, 336066 |

## I01156

**Kyv Sharpshooter Nass** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dranik/%2523Kyv_Sharpshooter_Nass.lua)

NPC candidates 336068

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_next\_hp\_event 45 |
| event\_hp · 10 | e.hp\_event == 45 | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dranik/%2523Kyv_Sharpshooter_Nass.lua#L12) boundless, defeat, senses, blind, down · hunt, question |
| event\_combat · 17>20 | e.joined → npc.valid and not npc:IsEngaged() | AddToHateList NPC.HateRandom, 1 |
| event\_combat · 17>24 | e.joined → npc.valid and not npc:IsEngaged() | AddToHateList NPC.HateRandom, 1 |
| event\_death\_complete · - | — | signal kyv\_controller · 336256, 336068 |

## I01157

**Lhranc** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dranik/%2523Lhranc.lua)

NPC candidates 336250, 90187

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | signal #Filligno\_the\_Slayer · 336098, 2 |
| event\_combat · 9 | e.joined | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dranik/%2523Lhranc.lua#L14) shadowknights, powerful, command, witness, indeed • CastSpell 17042, NPC.Target.ID • set\_timer "defiled", 4000 |
| event\_combat · 15 | otherwise | set\_timer "reset", 900000 |
| event\_timer · 22 | e.timer == "reset" | depop |
| event\_timer · 26 | e.timer == "defiled" | CastSpell 3955, NPC.Target.ID • set\_timer "defiled", 60\*1000 |

## I01172

**Lirah the Bridgekeeper** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dranik/Lirah_the_Bridgekeeper.lua)

NPC candidates 336153

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "spawnevent", 3 \* 1000 |
| event\_timer · 6 | e.timer == "spawnevent" | stop\_timer "spawnevent" • unique\_spawn a\_Dragorn\_Protector · 336011, 0, 0, 821, 457, 133, 250 • unique\_spawn a\_Dragorn\_Protector · 336129, 0, 0, 789, 457, 133, 250 |
| event\_timer · 14 | e.timer == "addone" | [L16 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dranik/Lirah_the_Bridgekeeper.lua#L16) assistance, thereafter, response, shortly, echoes • stop\_timer "addone" • unique\_spawn a\_Dragorn\_Protector · 336011, 0, 0, 753, 937, 147, 250 |
| event\_timer · 19 | e.timer == "addtwo" | [L21 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dranik/Lirah_the_Bridgekeeper.lua#L21) assistance, thereafter, response, shortly, echoes • stop\_timer "addtwo" • unique\_spawn a\_Dragorn\_Protector · 336129, 0, 0, 753, 937, 147, 250 |
| event\_timer · 24>27 | e.timer == "aggrolink" → npc.valid and not npc:IsEngaged() and (npc.NPCTypeID == 336129 or npc.NPCTypeID == 336011) | AddToHateList NPC.HateRandom, 1 |
| event\_timer · 31 | e.timer == "checkadds" | stop\_timer "checkadds" |
| event\_timer · 31>33 | e.timer == "checkadds" → not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(336011) | [L34 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dranik/Lirah_the_Bridgekeeper.lua#L34) assistance, thereafter, response, shortly, echoes • unique\_spawn a\_Dragorn\_Protector · 336011, 0, 0, 753, 937, 147, 250 |
| event\_timer · 31>37 | e.timer == "checkadds" → not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(336129) | [L38 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dranik/Lirah_the_Bridgekeeper.lua#L38) assistance, thereafter, response, shortly, echoes • unique\_spawn a\_Dragorn\_Protector · 336129, 0, 0, 753, 937, 147, 250 |
| event\_signal · 45 | e.signal == 1 | set\_timer "addone", 60 \* 1000 |
| event\_signal · 47 | e.signal == 2 | set\_timer "addtwo", 60 \* 1000 |
| event\_combat · 53 | e.joined | set\_timer "aggrolink", 3 \* 1000 • set\_timer "checkadds", 5 \* 1000 |
| event\_combat · 56 | otherwise | stop\_timer "aggrolink" • stop\_timer "checkadds" |

## I01158

**Murkglider Breeder** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dranik/%2523Murkglider_Breeder.lua)

NPC candidates 336201

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | set\_timer "adds", 15 \* 1000 |
| event\_combat · 4 | otherwise | stop\_timer "adds" |
| event\_timer · 10 | e.timer == "adds" | spawn2 Murkglider\_Spawn · 336213, 0, 0, xloc, yloc, zloc, heading |

## I01173

**Natvil** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dranik/Natvil.lua)

NPC candidates 336078

**Inputs** · hail \| cleric\_epic \| 5

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6>7 | qglobals\["cleric\_epic"\] ~= nil and qglobals\["cleric\_epic"\] \>= "5" and e.message:findi("hail") → player:HasItem(9955) | [L8 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dranik/Natvil.lua#L8) Impressive, Globe, Discordant, Energy, craftsmanship, enhancement, completing, originally, sufficient · request |
| event\_say · 6>7>9 | qglobals\["cleric\_epic"\] ~= nil and qglobals\["cleric\_epic"\] \>= "5" and e.message:findi("hail") → player:HasItem(9955) → qglobals\["cleric20"\] == nil | set\_global "cleric20", "1", 5, "F" |
| event\_say · 6>12 | qglobals\["cleric\_epic"\] ~= nil and qglobals\["cleric\_epic"\] \>= "5" and e.message:findi("hail") → otherwise | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dranik/Natvil.lua#L13) Discord, Brewing, salutations, creatures, resonance, evaluate, finished · request, greeting |
| event\_say · 15 | player:HasItem(47100) | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dranik/Natvil.lua#L16) Discord, properties, lifetime, studying, amazing, metals · greeting |
| event\_trade · 24 | ? #56014 + Globe of Discordant Energy #47100 + ? #9955 | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dranik/Natvil.lua#L25) Amazing, Quickly, everything, complete, deftly, itself, shield · request • [L30 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dranik/Natvil.lua#L30) 10, ability, gained, points • SummonItem ? #20076 • AddEXP 10000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01178

**player** · quest lead, shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dranik/player.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_loot · 2>4>5 | NPC:Class() == "Warrior" and e.item.ID == 60321 and e.corpse.NPCTypeID==336091 → qglobals\["warrior\_epic"\] == "15" → qglobals\["warrior\_epic\_dranik"\] == nil | spawn2 a\_chest · 283157, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • set\_global "warrior\_epic\_dranik", "1", 5, "F" |
| event\_loot · 14>16>17 | NPC:Class() == "Beastlord" and e.item.ID == 52910 → qglobals\["beast\_epic"\] == "16" → qglobals\["beast\_epic\_dran"\] == nil | spawn2 a\_chest · 283157, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • set\_global "beast\_epic\_dran", "1", 5, "F" |
| event\_loot · 26>28>29 | NPC:Class() == "Druid" and e.item.ID == 62859 → qglobals\["druid\_epic"\] == "7" → qglobals\["druid\_chest\_dranik"\] == nil | spawn2 a\_chest · 283157, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • set\_global "druid\_chest\_dranik", "1", 5, "F" |
| event\_loot · 38>40>41 | NPC:Class() == "Shaman" and e.item.ID == 57315 → qglobals\["shaman\_epic"\] == "11" → qglobals\["shaman\_chest\_dranik"\] == nil | spawn2 a\_chest · 893, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • set\_global "shaman\_chest\_dranik", "1", 5, "F" |
| event\_loot · 50>52>53 | NPC:Class() == "Necromancer" and (e.item.ID == 55940 or e.item.ID == 55932) → qglobals\["necro\_epic"\] == "5" → qglobals\["nec\_chest\_dranik"\] == nil | spawn2 a\_chest · 893, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • set\_global "nec\_chest\_dranik", "1", 5, "F" |
| event\_loot · 62>64>65 | NPC:Class() == "Shadow Knight" and e.item.ID == 55903 → qglobals\["shadowknight\_epic"\] == "11" → qglobals\["sk\_chest\_dranik"\] == nil | spawn2 a\_chest · 893, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • set\_global "sk\_chest\_dranik", "1", 5, "F" |

## I01159

**Rargari the Destroyer** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dranik/%2523Rargari_the_Destroyer.lua)

NPC candidates 336244

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "tether", 2000 |
| event\_timer · 6 | NPC:CalculateDistance(NPC.SpawnPointX, NPC.SpawnPointY, NPC.SpawnPointZ) \>200 | SetHP NPC.MaxHP • CastSpell 3791, NPC.ID |
| event\_combat · 15 | not e.joined | MoveTo NPC.X, NPC.Y, NPC.Z, NPC.Heading, true |

## I01179

**script init** · shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dranik/script_init.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | load\_encounter 'battlemaster' |
| file · - | — | load\_encounter 'tiorpat' |

## I01160

**Souldrainer** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dranik/%2523Souldrainer.lua)

NPC candidates 336162

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 2700 \* 1000 |
| event\_timer · 9 | e.timer == "depop" | depop\_with\_timer |

## I01180

**sverins trap** · quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dranik/sverins_trap.lua)

NPC candidates 336229

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity NPC.X - 50, NPC.X + 50, NPC.Y - 50, NPC.Y + 50 |
| event\_enter · 8 | qglobals\["ranger\_epic"\] == "3" and qglobals\["ranger\_epic\_dranik"\] == nil and player:HasItem(62623) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(336001) | set\_global "ranger\_epic\_dranik", "1", 2, "H2" • set\_timer "ranger\_epic\_depop", 30\*60\*1000 • load\_encounter 'ranger\_1\_5' • spawn2 #Sverins\_Fireskin · 336002, 0, 0, -961.3, 2308, -160, 252 • spawn2 #Uisima\_Lord\_of\_the\_Depths · 336001, 0, 0, -919.6, 2308, -160, 252 • spawn2 #a\_fireskin\_acolyte · 336230, 0, 0, -904, 2261, -160, 488 • spawn2 #a\_fireskin\_acolyte · 336230, 0, 0, -929, 2251, -160, 494 • spawn2 #a\_fireskin\_acolyte · 336230, 0, 0, -972, 2251, -160, 30 • spawn2 #a\_fireskin\_acolyte · 336230, 0, 0, -997, 2276, -160, 62 • spawn2 #a\_fireskin\_acolyte · 336230, 0, 0, -977, 2158, -160, 0 • spawn2 #a\_fireskin\_acolyte · 336230, 0, 0, -941, 2251, -160, 30 • spawn2 #a\_fireskin\_acolyte · 336230, 0, 0, -865, 2179, -160, 466 |
| event\_timer · 25 | e.timer=="ranger\_epic\_depop" | stop\_timer "ranger\_epic\_depop" • depop\_all 336002 • depop\_all 336001 • depop\_all 336230 • depop\_all 336000 |

## I01161

**Ukun Fleshhunter** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dranik/%2523Ukun_Fleshhunter.lua)

NPC candidates 336136

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 2700 \* 1000 |
| event\_timer · 9 | e.timer == "depop" | depop\_with\_timer |

## I01162

**Wren Simsy** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dranik/%2523Wren_Simsy.lua)

NPC candidates 336253

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 30\*60\*1000 |
| event\_spawn · - | — | set\_timer "kill\_daig", 1500 |
| event\_timer · 7 | e.timer=="depop" | depop\_all 336255 • depop |
| event\_timer · 10 | e.timer=="kill\_daig" | signal #Daignal\_the\_Revered · 336063, 1, 1000 • stop\_timer "kill\_daig" • DoAnim 87 |
| event\_timer · 19 | e.timer=="check\_players" | stop\_timer "check\_players" |
| event\_timer · 19>24>27 | e.timer=="check\_players" → client.valid and NPC:CalculateDistance(client.X, client.Y, client.Z) \<=300 → num\_players \> 4 | AddToHateList NPC.HateRandom, 1 • spawn2 #a\_shadowed\_assassin · 336255, 0, 0, NPC.X-10, NPC.Y+10, NPC.Z, NPC.Heading |
| event\_combat · 36 | e.joined | set\_timer "check\_players", 1000 • AddToHateList NPC.HateRandom, 1 • spawn2 #a\_shadowed\_assassin · 336255, 0, 0, NPC.X+10, NPC.Y+10, NPC.Z, NPC.Heading • AddToHateList NPC.HateRandom, 1 • spawn2 #a\_shadowed\_assassin · 336255, 0, 0, NPC.X-10, NPC.Y+10, NPC.Z, NPC.Heading |
| event\_combat · 40 | otherwise | stop\_timer "check\_players" |
| event\_death\_complete · - | — | depop\_all 336255 |

## I01167

**Zun\`Muram Volklana** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dranik/336141.lua)

NPC candidates 336141

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_next\_hp\_event 85 |
| event\_hp · 7 | e.hp\_event == 85 | [L11 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dranik/336141.lua#L11) Zun, Muram, Volklana, Cowardly, shouts, fight, worms • stop\_timer "terror" • set\_next\_inc\_hp\_event 87 |
| event\_hp · 12 | e.inc\_hp\_event == 87 | set\_next\_hp\_event 85 |
| event\_timer · 31 | e.timer == "terror" | CastTerror CastTerror NPC |
| event\_combat · 37 | e.joined and NPC.HPRatio \> 85 | set\_timer "terror", 5000 • CastTerror CastTerror NPC |
| event\_combat · 40 | otherwise | stop\_timer "terror" |

