# Northern Plains of Karana · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a dire griffon](#i04220) · [A Mystic Voice](#i04199) · [a plains dragon](#i04198) · [A Tainted Beast](#i04200) · [a tiny skeleton](#i04221) · [Capt Linarius](#i04201) · [Cordelia Minster](#i04202) · [Ezmirella](#i04203) · [Fixxin Followig](#i04204) · [Flighty Azure Wisp](#i04205) · [Gorri Fallstine](#i04206) · [Guard Bartley](#i04207) · [Guard Fredrick](#i04208) · [Guard Oystin](#i04209) · [Guard Shilster](#i04210) · [Guard Stanard](#i04211) · [Guard Westyn](#i04212) · [Innkeep James](#i04213) · [Mrysila](#i04214) · [Norrath Scion](#i04215) · [Romi](#i04216) · [Triathalon Token](#i04197) · [Watchman Dexlin](#i04217) · [withered treant](#i04222) · [Xanuusus](#i04218) · [Zahal the Vile](#i04219)

## I04220

**a dire griffon** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northkarana/a_dire_griffon.lua)

NPC candidates 13129

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_next\_hp\_event 80 |
| event\_hp · 13 | eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(dragon\_id) | set\_next\_hp\_event 80 |
| event\_hp · - | — | spawn2 #a\_plains\_dragon · dragon\_id, 0, 0, x, y, z, h |
| event\_hp · - | — | depop\_with\_timer |

## I04199

**A Mystic Voice** · dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northkarana/A_Mystic_Voice.lua)

NPC candidates 13114

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "nkar15min", 10 \* 60 \*1000 |
| event\_timer · 6 | e.timer == "nkar15min" | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northkarana/A_Mystic_Voice.lua#L8) Luclin, Spires, gathering, minutes, active, become, portal · directions • stop\_timer "nkar15min" • set\_timer "nkar5min", 2 \* 60 \* 1000 |
| event\_timer · 10 | e.timer == "nkar5min" | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northkarana/A_Mystic_Voice.lua#L12) reminder, minutes, active, become, portal • stop\_timer "nkar5min" • set\_timer "nkar3min", 60 \* 1000 |
| event\_timer · 14 | e.timer == "nkar3min" | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northkarana/A_Mystic_Voice.lua#L16) Two, Spires, teleportation, prepared, minutes, circle, inside • stop\_timer "nkar3min" • set\_timer "nkar2min", 60 \* 1000 |
| event\_timer · 18 | e.timer == "nkar2min" | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northkarana/A_Mystic_Voice.lua#L20) Spires, teleportation, prepared, circle, inside, minute • stop\_timer "nkar2min" • set\_timer "nkar1min", 60 \* 1000 |
| event\_timer · 22 | e.timer == "nkar1min" | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northkarana/A_Mystic_Voice.lua#L24) Luclin, Spires, active, become, circle, inside, person • stop\_timer "nkar1min" • set\_global "nexus", "1", 3, "S60" • set\_timer "nkar15min", 10 \* 60 \*1000 |

## I04198

**a plains dragon** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northkarana/%2523a_plains_dragon.lua)

NPC candidates 13130

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 8 | not e.joined and NPC.HPRatio \< 97 | set\_timer "depop", 12000 |
| event\_combat · 10 | e.joined | stop\_timer "depop)" |
| event\_timer · 16 | NPC.HPRatio == 100 | depop |

## I04200

**A Tainted Beast** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northkarana/A_Tainted_Beast.lua)

NPC candidates 13131

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "despawn", 60 \* 1000 |
| event\_combat · 7 | e.joined | stop\_timer "despawn" |
| event\_combat · 10 | otherwise | set\_timer "despawn", 60 \* 1000 |
| event\_timer · 17 | e.timer == "despawn" | stop\_timer e.timer • depop |

## I04221

**a tiny skeleton** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northkarana/a_tiny_skeleton.lua)

NPC candidates 13120

Source text matches [T02620](../../zones/northkarana/t-northkarana.md#t02620). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## I04201

**Capt Linarius** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northkarana/Capt_Linarius.lua)

NPC candidates 13053

**Inputs** · hail / corrupt guards / local dangers / lord grimrot

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 6 | e.joined | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northkarana/Capt_Linarius.lua#L7) Time · conflict · variable • [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northkarana/Capt_Linarius.lua#L8) infamous, another, villain, land |
| event\_say · 13 | e.message:findi("hail") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northkarana/Capt_Linarius.lua#L14) \[local dangers / corrupt guards\] · Qeynos, While, traveler, corrupt, dangers, guards, rumors · greeting |
| event\_say · 15 | e.message:findi("corrupt guards") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northkarana/Capt_Linarius.lua#L16) dissension, traitorous, bracelet, resident, corrupt · request, hunt, directions, gratitude, conflict |
| event\_say · 17 | e.message:findi("local dangers") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northkarana/Capt_Linarius.lua#L18) \[Lord Grimrot\] · Lately, Lord, Grimrot, dangers, telling, guards, plains, report |
| event\_say · 19 | e.message:findi("lord grimrot") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northkarana/Capt_Linarius.lua#L20) Lord, Grimrot, Temple, Life, Journey, Qeynos, Camlend, Serbold, shadowknight, powerful, reported, raising, guards · directions |
| event\_trade · 27 | player:GetFaction(NPC) \<= 6 and Guard Bracelet #13303 | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northkarana/Capt_Linarius.lua#L28) Plains, Karana, corruption, promising, littered, roadways, nothing · directions, gratitude • SummonItem pool Bunker Battle Blade #5369 \| Round Shield #9002 \| Targ Shield #9003 \| Fine Steel Warhammer #6350 \| Fine Steel Dagger #7350 \| Bronze Long Sword #5027 \| Bronze Bracers #4209 \| Reinforced Boots #2248 \| Tentacle Whip #5310 • Faction Guards of Qeynos #262 10 • Faction Antonius Bayle #219 10 • Faction Corrupt Qeynos Guards #230 -10 • Faction Circle of Unseen Hands #223 -10 • Faction Merchants of Qeynos #291 10 • AddEXP 48000 • GiveCash 0, 0, 8, 0 |
| event\_trade · 38 | Guard Bracelet #13304 | [L39 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northkarana/Capt_Linarius.lua#L39) Prepare, defender, guard, loyal, slain, fool · conflict • attack player.Name |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04202

**Cordelia Minster** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northkarana/Cordelia_Minster.lua)

NPC candidates 13037

**Inputs** · hail / flute

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 14 | e.message:findi("hail") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northkarana/Cordelia_Minster.lua#L15) \[flute\] · Cordelia, traveling, however, afraid, flute, piper · greeting |
| event\_say · 16 | e.message:findi("flute") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northkarana/Cordelia_Minster.lua#L17) Karana, appreciative, southern, bandits, hermit, plains · directions |
| event\_trade · 24 | Cracked Flute #13310 | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northkarana/Cordelia_Minster.lua#L25) adventurer, practice, little, belly, food · gratitude • SummonItem Winds of Karana sheet 2 #13119 • Faction Guards of Qeynos #262 1 • Faction Knights of Truth #281 1 • Faction League of Antonican Bards #284 5 • Faction Mayong Mistmoore #285 -1 • Faction Ring of Scale #304 -1 • AddEXP 1000 • GiveCash 0, 1, 0, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04203

**Ezmirella** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northkarana/Ezmirella.lua)

NPC candidates 13097

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northkarana/Ezmirella.lua#L5) Ezmirella, welcome · greeting |
| event\_trade · 12 | Silver Wand #6338 + gold 50 | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northkarana/Ezmirella.lua#L13) Raine, Beteria, Erudin, Library, Tip, 50, enchantment, complete, blessed, golden, silver · trade • SummonItem Blessed Silver Wand #6339 • AddEXP 1000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04204

**Fixxin Followig** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northkarana/Fixxin_Followig.lua)

NPC candidates 13063

**Inputs** · hail / fangbreaker / werewolves / enchanted blade / creepies

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 9 | e.message:findi("hail") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northkarana/Fixxin_Followig.lua#L10) \[Fangbreakers / werewolves / creepies\] · Fixxin, Nice, Fangbreakers, werewolves, creepies, hunting, moniker, member · greeting · variable |
| event\_say · 11 | e.message:findi("fangbreaker") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northkarana/Fixxin_Followig.lua#L12) \[werewolf\] · Fangbreakers, werewolf, hunters, heard, best · question |
| event\_say · 13 | e.message:findi("werewolves") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northkarana/Fixxin_Followig.lua#L14) \[enchanted blade\] · bloodlust, condition, enchanted, innocent, populace |
| event\_say · 15 | e.message:findi("enchanted blade") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northkarana/Fixxin_Followig.lua#L16) Interested, Fixxin, Followigs, Silvery, Blades, lycanthropes, enchanted, planning, wouldn't, hunting · request, trade, question |
| event\_say · 17 | e.message:findi("creepies") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northkarana/Fixxin_Followig.lua#L18) Besides, Especially, enchantments, occasional, protecting, bruisers, griffons |
| event\_trade · 23 | Silver Bar #16500 | [L24 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northkarana/Fixxin_Followig.lua#L24) lycanthropes, enchanted, heartily, promised, weapons · hunt, gratitude · variable • SummonItem Fixxin Followigs Silvery Blades #18178 • Faction Karana Residents #345 10 • Faction Guards of Qeynos #262 10 • Faction Priests of Life #341 10 • Faction Knights of Thunder #280 10 • AddEXP 500 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04205

**Flighty Azure Wisp** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northkarana/Flighty_Azure_Wisp.lua)

NPC candidates 13123

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 600000 |
| event\_timer · - | — | stop\_timer "depop" |
| event\_timer · - | — | depop |
| event\_combat · 11 | e.joined | stop\_timer "depop" |
| event\_combat · 13 | otherwise | set\_timer "depop", 600000 |
| event\_death\_complete · - | — | stop\_timer "depop" |

## I04206

**Gorri Fallstine** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northkarana/Gorri_Fallstine.lua)

NPC candidates 13124

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northkarana/Gorri_Fallstine.lua#L4) important, someone, waiting, afraid, arrive · variable |
| event\_trade · 11 | Fire Beetle Eye #10307 + Fire Beetle Eye #10307 + Fire Beetle Eye #10307 + Fire Beetle Eye #10307 or Fire Beetle Eye #10307 + Fire Beetle Eye #10307 + Fire Beetle Eye #10307 or Fire Beetle Eye #10307 + Fire Beetle Eye #10307 or Fire Beetle Eye #10307 | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northkarana/Gorri_Fallstine.lua#L15) gratitude · variable |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04207

**Guard Bartley** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northkarana/Guard_Bartley.lua)

NPC candidates 13035

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northkarana/Guard_Bartley.lua#L3) Time · conflict · variable |

## I04208

**Guard Fredrick** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northkarana/Guard_Fredrick.lua)

NPC candidates 13041

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northkarana/Guard_Fredrick.lua#L3) Time · conflict · variable |

## I04209

**Guard Oystin** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northkarana/Guard_Oystin.lua)

NPC candidates 13054

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northkarana/Guard_Oystin.lua#L3) Time · conflict · variable |

## I04210

**Guard Shilster** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northkarana/Guard_Shilster.lua)

NPC candidates 13021

**Inputs** · hail / contraband / antonius

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_waypoint\_arrive · 11 | e.wp == 2 | [L12 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northkarana/Guard_Shilster.lua#L12) Blackburrow, Load, arrested, stumbles, privacy, cause, enjoy · trade |
| event\_waypoint\_arrive · 13 | e.wp == 3 | [L14 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northkarana/Guard_Shilster.lua#L14) Back, supposed, whatever, bridge, loudly, burps · directions |
| event\_say · 19 | e.message:findi("hail") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northkarana/Guard_Shilster.lua#L20) \[contraband / Antonius\] · Blackburrow, Stout, Don't, Antonius, considered, contraband, smuggled, anyway, bottle · request, trade, question |
| event\_say · 21 | e.message:findi("contraband") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northkarana/Guard_Shilster.lua#L22) Don't, Blackburrow, Stout, considered, contraband, already, exactly, selling · trade |
| event\_say · 23 | e.message:findi("antonius") | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northkarana/Guard_Shilster.lua#L24) clueless, swimming, dwarven, froglok, longer |
| event\_trade · 31 | gold 5 | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northkarana/Guard_Shilster.lua#L32) caught, didn't, sport • SummonItem Black Burrow Stout #13107 • Faction Guards of Qeynos #262 -1 • Faction Kane Bayle #273 10 • Faction Corrupt Qeynos Guards #230 1 • Faction Circle of Unseen Hands #223 10 • Faction Bloodsabers #221 10 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04211

**Guard Stanard** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northkarana/Guard_Stanard.lua)

NPC candidates 13034

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northkarana/Guard_Stanard.lua#L3) Time · conflict · variable |

## I04212

**Guard Westyn** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northkarana/Guard_Westyn.lua)

NPC candidates 13055

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northkarana/Guard_Westyn.lua#L3) Time · conflict · variable |

## I04213

**Innkeep James** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northkarana/Innkeep_James.lua)

NPC candidates 13074

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 6 | Full Muffin Crate #1839 | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northkarana/Innkeep_James.lua#L7) Karana, gratitude, together, deepest, muffins, payment • GiveCash 0, 0, 8, 0 • Faction Merchants of Qeynos #291 2 • Faction Circle of Unseen Hands #223 -1 • Faction Antonius Bayle #219 1 • Faction Coalition of Tradefolk #229 1 • Faction Guards of Qeynos #262 1 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04214

**Mrysila** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northkarana/Mrysila.lua)

NPC candidates 13067

**Inputs** · hail / concordance of research / interested

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northkarana/Mrysila.lua#L8) \[Concordance of Research\] · Mrysila, Concordance, Research, custodian |
| event\_say · 9 | e.message:findi("concordance of research") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northkarana/Mrysila.lua#L10) \[interested\] · Concordance, Research, Runes, researching, interested, research', academia, volumes |
| event\_say · 11 | e.message:findi("interested") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northkarana/Mrysila.lua#L12) Runes, Research, Concordance, lightstone, research', whichever, greater, several · request |
| event\_trade · 19 | player:GetFaction(NPC) \> 6 | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northkarana/Mrysila.lua#L20) reputation, materials, research, entrust, poor |
| event\_trade · 21 | Lightstone #10300 | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northkarana/Mrysila.lua#L22) Runes, Research, lightstone, research', copy · gratitude, question • SummonItem pool Runes and Research Volume I #18175 \| Runes and Research Volume II #18176 • AddEXP 14500 |
| event\_trade · 26 | Greater Lightstone #10400 | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northkarana/Mrysila.lua#L27) Concordance, Research, lightstone, research', greater · gratitude, question • SummonItem Concordance of Research #17504 • AddEXP 16000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04215

**Norrath Scion** · quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northkarana/Norrath_Scion.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 120, xloc + 120, yloc - 120, yloc + 120 |
| event\_enter · - | — | set\_global "spire\_nk", "1", 1, "F" |

## I04216

**Romi** · say · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northkarana/Romi.lua)

NPC candidates 13066

See the source for control flow or shared behavior.

## I04197

**Triathalon Token** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northkarana/%2523Triathalon_Token.lua)

NPC candidates 13122

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 8 | e.message:findi("hail") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northkarana/%2523Triathalon_Token.lua#L9) Quickly, finish, shoes, race · request · variable |
| event\_trade · 16 | Journeyman's Boots #2300 | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northkarana/%2523Triathalon_Token.lua#L17) Eldarian, fast · request • SummonItem Warm Pulsing Treant Heart #20695 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04217

**Watchman Dexlin** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northkarana/Watchman_Dexlin.lua)

NPC candidates 13112

**Inputs** · hail / pesky skeletons / brave fighter

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northkarana/Watchman_Dexlin.lua#L5) \[pesky skeletons\] · Most, residents, skeletons, tolerate, someone, gnomes · directions, standing |
| event\_say · 6 | e.message:findi("pesky skeletons") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northkarana/Watchman_Dexlin.lua#L7) \[brave fighter\] · Gemchoppers, Anon's, Antonica, necromancers, ak'anon's, pocketful, practiced, skeletons · directions |
| event\_say · 8 | e.message:findi("brave fighter") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northkarana/Watchman_Dexlin.lua#L9) Fill, matters, remains, suffice, depart, exists · request, directions • SummonItem Empty Tin Box #17986 • set\_timer "spawns", 10000 |
| event\_trade · 18 | Box Full of Tiny Bones #12376 | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northkarana/Watchman_Dexlin.lua#L19) Work, Unfortunately, Lord, Jenork, Gem, Choppers, Farewell, investigate, ak'anon, deliver, matters, friend · request, gratitude • SummonItem Box of Undead Brownie Bones #12378 • Faction Gem Choppers #255 15 • Faction Merchants of Ak\`Anon #288 15 • Faction King Ak\`Anon #333 15 • Faction Dark Reflection #238 -15 • AddEXP 10000 • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_timer · 33 | e.timer == "spawns" | stop\_timer "spawns" • spawn2 a\_tiny\_skeleton · 13120, 106, 0, -1839, 829, 18, 0 • spawn2 a\_tiny\_skeleton · 13120, 106, 0, -2149, 10351, 18, 0 • spawn2 a\_tiny\_skeleton · 13120, 106, 0, -1713, 1075, 17, 0 • spawn2 a\_tiny\_skeleton · 13120, 106, 0, -1690, 363, -7, 0 • spawn2 a\_tiny\_skeleton · 13120, 106, 0, -2604, 222, -44, 0 |

## I04222

**withered treant** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northkarana/withered_treant.lua)

NPC candidates 13058

**Inputs** · hail / dark god / sickness

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northkarana/withered_treant.lua#L4) Throughout, Agents, afflicted, blackened, creatures, happening, sickness |
| event\_say · 5 | e.message:findi("dark god") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northkarana/withered_treant.lua#L6) Around, Few, pestilence, recognize, sickness, believe, bringer · request |
| event\_say · 7 | e.message:findi("sickness") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northkarana/withered_treant.lua#L8) Tunare, Karana, Somewhere, Three, corruption, mountains, building, darkness, mountain · request, directions |
| event\_trade · 15 | Chunk of Tundra #20690 + Clean Lakewater #20689 + Ancient Rock #20688 | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northkarana/withered_treant.lua#L16) Corruption, Flow, Karana's, interrupt, somewhere, cleansed, between, quickly • SummonItem Warm Pulsing Treant Heart #20695 • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04218

**Xanuusus** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northkarana/Xanuusus.lua)

NPC candidates 13061

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northkarana/Xanuusus.lua#L8) Xanuusus, Stormreapers, branches, beneath, welcome, mighty, small · greeting |
| event\_trade · 15 | Refined Mithril Blade #20483 + Shattered Emerald of Corruption #20484 | [L16 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northkarana/Xanuusus.lua#L16) Thus, Innoruuk, Through, Continue, corruption, remembered, channels, creature, nature's • SummonItem Earthcaller #20488 • AddEXP 2500000 |
| event\_trade · 20 | Cleansed Spirit of Kunark #20699 + Cleansed Spirit of Faydwer #20697 + Cleansed Spirit of Antonica #20698 + Elaborate Scimitar #20440 | [L21 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northkarana/Xanuusus.lua#L21) Through, corruption, dedication, blessings, continue, possible · request · variable • SummonItem Nature Walkers Scimitar #20490 • AddEXP 2500000 |
| event\_trade · 25 | Case of Jumjum Juice #13411 | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northkarana/Xanuusus.lua#L26) Heh, Excellent, Tagglefoots, longing, trouble, jumjum, fresh, juice · request, gratitude • SummonItem pool Carrot #13977 \| Pine Needles #13083 • Faction Storm Reapers #355 5 • Faction Mayor Gubbin #286 5 • Faction Merchants of Rivervale #292 5 • Faction Unkempt Druids #324 -5 • AddEXP 500 • GiveCash 0, 1, 0, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04219

**Zahal the Vile** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northkarana/Zahal_the_Vile.lua)

NPC candidates 13078

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 #Regis\_the\_Reverent · 13042, 0, 0, -1560, 1450, 50, 251 |

