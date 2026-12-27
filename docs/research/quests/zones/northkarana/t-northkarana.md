# Northern Plains of Karana · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a tiny skeleton](#t02620) · [Bilbis Briar](#t02603) · [Brother Nallin](#t02604) · [Bunu Stoutheart](#t02605) · [Capt Linarius](#t02606) · [Cordelia Minster](#t02607) · [Cory Bumbleye](#t02608) · [Ezmirella](#t02609) · [Fixxin Followig](#t02610) · [Gorri Fallstine](#t02611) · [Guard Shilster](#t02612) · [Innkeep James](#t02613) · [Mrysila](#t02614) · [Nul Aleswiller](#t02615) · [Romella](#t02616) · [Watchman Dexlin](#t02617) · [withered treant](#t02621) · [Xanuusus](#t02618) · [Zahal the Vile](#t02619)

## T02620

**a tiny skeleton** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/northkarana/a_tiny_skeleton.lua)

NPC candidates 13120

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 3600000 |
| event\_timer · 6 | e.timer == "depop" | depop |

## T02603

**Bilbis Briar** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/northkarana/Bilbis_Briar.lua)

NPC candidates 13075

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "pick\_up", 2000 |
| event\_timer · 7 | e.timer == "pick\_up" | [L9 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/northkarana/Bilbis_Briar.lua#L9) ground, picks |

## T02604

**Brother Nallin** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/northkarana/Brother_Nallin.lua)

NPC candidates 13049

**Inputs** · hail / cure disease / cure poison / temple of life / heal

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= 0 | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/northkarana/Brother_Nallin.lua#L4) \[Temple of Life / cure poison / cure disease\] · Prime, Healer, Brother, Nallin, Temple, Life, dispatched, dangerous, residents, disease, assist |
| event\_say · 2>5 | e.message:findi("hail") → otherwise | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/northkarana/Brother_Nallin.lua#L6) Until, Temple, Life, unwelcome, disgusts, presence, yourself, change |
| event\_say · 8>9 | e.message:findi("cure disease") → player:GetFactionValue(NPC) \>= 0 | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/northkarana/Brother_Nallin.lua#L10) Prime, Healer, First, Temple, Life, offering, disease, coins, power, body · trade |
| event\_say · 8>11 | e.message:findi("cure disease") → otherwise | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/northkarana/Brother_Nallin.lua#L12) Until, Temple, Life, unwelcome, disgusts, presence, yourself, change |
| event\_say · 14>15 | e.message:findi("cure poison") → player:GetFactionValue(NPC) \>= 0 | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/northkarana/Brother_Nallin.lua#L16) residents, donation, flasks, plains, poison |
| event\_say · 14>17 | e.message:findi("cure poison") → otherwise | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/northkarana/Brother_Nallin.lua#L18) Until, Temple, Life, unwelcome, disgusts, presence, yourself, change |
| event\_say · 20 | e.message:findi("temple of life") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/northkarana/Brother_Nallin.lua#L21) Within, Qeynos, Priests, Life, Temple, Prime, Healer, Rodcet, Nife, tribute, people, found, walls, home · trade |
| event\_say · 22 | e.message:findi("heal") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/northkarana/Brother_Nallin.lua#L23) High, Priests, Temple, Life, Qeynos, authorized, certain, however, perform, service |
| event\_trade · 30 | player:GetFactionValue(NPC) \>= 0 and Water Flask #13006 + Water Flask #13006 + Water Flask #13006 + Water Flask #13006 | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/northkarana/Brother_Nallin.lua#L31) Rodcet, Nife, breathe, banish, within, body, evil • CastSpell 203, player.ID |
| event\_trade · 33 | player:GetFactionValue(NPC) \>= 0 and gold 5 | [L34 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/northkarana/Brother_Nallin.lua#L34) Rodcet, Nife, breathe, banish, within, body, evil • CastSpell 213, player.ID |
| event\_trade · 36 | otherwise | [L37 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/northkarana/Brother_Nallin.lua#L37) Until, Temple, Life, unwelcome, disgusts, presence, yourself, change |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02605

**Bunu Stoutheart** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/northkarana/Bunu_Stoutheart.lua)

NPC candidates 13062

**Inputs** · hail / fangbreaker / werewolves \| lycanthrope \| werewolf / halas

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "follow", 1000 |
| event\_timer · 6>9 | e.timer == "follow" → mobtypeID | follow follow\_mob, 15 • stop\_timer "follow" |
| event\_say · 18 | e.message:findi("hail") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/northkarana/Bunu_Stoutheart.lua#L19) \[Fangbreakers\] · Bunu, Stoutheart, Fangbreakers, Tribunal, serves, shaman, loyal · greeting · variable |
| event\_say · 20 | e.message:findi("fangbreaker") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/northkarana/Bunu_Stoutheart.lua#L21) \[lycanthrope\] · Fangbreakers, Norrath's, bloodthirsty, lycanthrope, foremost, hunters, justice · request |
| event\_say · 22 | e.message:findi("werewolves") or e.message:findi("lycanthrope") or e.message:findi("werewolf") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/northkarana/Bunu_Stoutheart.lua#L23) Lycanthropes, responsibility, atrocities, themselves, transforms, werewolves |
| event\_say · 24 | e.message:findi("halas") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/northkarana/Bunu_Stoutheart.lua#L25) Halas, Everfrost, Peaks, Plains, Karana, nestled, years, deep, home · greeting |

## T02606

**Capt Linarius** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/northkarana/Capt_Linarius.lua)

NPC candidates 13053

**Inputs** · hail / corrupt guards / local dangers / lord grimrot

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/northkarana/Capt_Linarius.lua#L3) \[local dangers / corrupt guards\] · Qeynos, While, traveler, corrupt, dangers, guards, rumors · greeting |
| event\_say · 4 | e.message:findi("corrupt guards") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/northkarana/Capt_Linarius.lua#L5) dissension, traitorous, bracelet, resident, corrupt · request, hunt, directions, gratitude, conflict |
| event\_say · 6 | e.message:findi("local dangers") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/northkarana/Capt_Linarius.lua#L7) \[Lord Grimrot\] · Lately, Lord, Grimrot, dangers, telling, guards, plains, report |
| event\_say · 8 | e.message:findi("lord grimrot") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/northkarana/Capt_Linarius.lua#L9) Lord, Grimrot, Temple, Life, Journey, Qeynos, Camlend, Serbold, shadowknight, powerful, reported, raising, guards · directions |
| event\_trade · 17 | player:GetFactionValue(NPC) \>= -100 and (cgb \> 0) | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/northkarana/Capt_Linarius.lua#L19) Plains, Karana, corruption, promising, littered, roadways, nothing · directions, gratitude • Faction Guards of Qeynos #262 10 • Faction Antonius Bayle #219 1 • Faction Corrupt Qeynos Guards #230 -1 • Faction Circle of Unseen Hands #223 -2 • Faction Merchants of Qeynos #291 1 • QuestReward pool Bunker Battle Blade #5369 \| Round Shield #9002 \| Bronze Bracers #4209 \| Bronze Battle Axe #5028 \| Bronze Scimitar #5034 \| Reinforced Boots #2248 \| Tentacle Whip #5310 \| Targ Shield #9003 \| Fine Steel Dagger #7350 \| Fine Steel Long Sword #5350 · XP 50000 · coin math.random(20)c 0s math.random(10)g 0p |
| event\_trade · 31 | Guard Bracelet #13304 | [L32 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/northkarana/Capt_Linarius.lua#L32) outstanding, dearly, killed, guard, fine · trade, conflict • attack player.Name |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02607

**Cordelia Minster** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/northkarana/Cordelia_Minster.lua)

NPC candidates 13037

**Inputs** · hail / flute

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 13 | e.message:findi("hail") | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/northkarana/Cordelia_Minster.lua#L14) \[flute\] · Cordelia, traveling, however, afraid, flute, piper · greeting |
| event\_say · 15 | e.message:findi("flute") | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/northkarana/Cordelia_Minster.lua#L16) Karana, appreciative, southern, bandits, hermit, plains · directions |
| event\_trade · 23 | A Cracked Flute #13310 | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/northkarana/Cordelia_Minster.lua#L24) adventurer, practice, little, belly, food · gratitude • Faction League of Antonican Bards #284 5 • Faction Knights of Truth #281 1 • Faction Guards of Qeynos #262 1 • Faction Ring of Scale #304 -1 • Faction Mayong Mistmoore #285 -1 • QuestReward Winds of Karana sheet 2 #13119 · XP 1000 · coin 0c math.random(5)s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02608

**Cory Bumbleye** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/northkarana/Cory_Bumbleye.lua)

NPC candidates 13064

**Inputs** · hail / fangbreaker / werewolves \| lycanthrope \| werewolf / rivervale

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "follow", 1000 |
| event\_timer · 6>9 | e.timer == "follow" → mobtypeID | follow follow\_mob, 25 • stop\_timer "follow" |
| event\_say · 19 | e.message:findi("hail") | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/northkarana/Cory_Bumbleye.lua#L20) \[lycanthrope / werewolves / Fangbreakers\] · Cory, Bumbleye, Heck, Fangbreakers, flea-bitten, lycanthrope, werewolves, careful, overrun · warning · variable |
| event\_say · 21 | e.message:findi("fangbreaker") | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/northkarana/Cory_Bumbleye.lua#L22) Fangbreaker, Antonica, werewolves, best, hunt · hunt |
| event\_say · 23 | e.message:findi("werewolves") or e.message:findi("lycanthrope") or e.message:findi("werewolf") | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/northkarana/Cory_Bumbleye.lua#L24) Peh, Werewolves, overgrown, infected, survives, werewolf, closely · hunt, conflict |
| event\_say · 25 | e.message:findi("rivervale") | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/northkarana/Cory_Bumbleye.lua#L26) \[werewolf\] · Rivervale, Fangbreakers, Misty, Thicket, werewolf, tracked, joined · question |

## T02609

**Ezmirella** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/northkarana/Ezmirella.lua)

NPC candidates 13097

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3>4 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= 0 | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/northkarana/Ezmirella.lua#L5) Ezmirella, welcome · greeting |
| event\_say · 3>6 | e.message:findi("hail") → otherwise | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/northkarana/Ezmirella.lua#L7) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_trade · 15 | Silver Wand #6338 + gold 50 | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/northkarana/Ezmirella.lua#L16) Raine, Beteria, Erudin, Library, Tip, 50, enchantment, complete, blessed, golden, silver · trade • QuestReward Blessed Silver Wand #6339 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02610

**Fixxin Followig** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/northkarana/Fixxin_Followig.lua)

NPC candidates 13063

**Inputs** · hail / fangbreaker / werewolves \| werewolf / enchanted blade / creepies / akanon

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "follow", 1000 |
| event\_timer · 7>10 | e.timer == "follow" → mobtypeID | follow follow\_mob, 35 • stop\_timer "follow" |
| event\_say · 20 | e.message:findi("hail") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/northkarana/Fixxin_Followig.lua#L21) \[Fangbreakers / werewolves / creepies\] · Fixxin, Nice, Fangbreakers, werewolves, creepies, hunting, moniker, member · greeting · variable |
| event\_say · 22 | e.message:findi("fangbreaker") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/northkarana/Fixxin_Followig.lua#L23) \[werewolf\] · Fangbreakers, werewolf, hunters, heard, best · question |
| event\_say · 24 | e.message:findi("werewolves") or e.message:findi("werewolf") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/northkarana/Fixxin_Followig.lua#L25) \[enchanted blade\] · bloodlust, condition, enchanted, innocent, populace |
| event\_say · 26 | e.message:findi("enchanted blade") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/northkarana/Fixxin_Followig.lua#L27) Interested, Fixxin, Followigs, Silvery, Blades, lycanthropes, enchanted, planning, wouldn't, hunting · request, trade, question |
| event\_say · 28 | e.message:findi("creepies") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/northkarana/Fixxin_Followig.lua#L29) Besides, Especially, enchantments, occasional, protecting, bruisers, griffons |
| event\_say · 30 | e.message:findi("akanon") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/northkarana/Fixxin_Followig.lua#L31) Anon, Nul, Freeport, traveling, ak'anon, parents, several, hooked |
| event\_trade · 38 | Silver Bar #16500 | [L39 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/northkarana/Fixxin_Followig.lua#L39) lycanthropes, enchanted, heartily, promised, weapons · hunt, gratitude · variable • Faction Karana Residents #345 1 • Faction Guards of Qeynos #262 1 • Faction Priests of Life #341 1 • Faction Knights of Thunder #280 1 • QuestReward Fixxin Followigs Silvery Blades #18178 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02611

**Gorri Fallstine** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/northkarana/Gorri_Fallstine.lua)

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/northkarana/Gorri_Fallstine.lua#L3) important, someone, waiting, afraid, arrive · variable |

## T02612

**Guard Shilster** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/northkarana/Guard_Shilster.lua)

NPC candidates 13021

**Inputs** · hail / contraband / antonius

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_waypoint\_arrive · 6 | e.wp == 2 | [L7 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/northkarana/Guard_Shilster.lua#L7) Blackburrow, Load, arrested, stumbles, privacy, cause, enjoy · trade |
| event\_waypoint\_arrive · 8 | e.wp == 3 | [L9 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/northkarana/Guard_Shilster.lua#L9) Back, supposed, whatever, bridge, loudly, burps · directions |
| event\_say · 14 | e.message:findi("hail") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/northkarana/Guard_Shilster.lua#L15) \[contraband / Antonius\] · Blackburrow, Stout, Don't, Antonius, considered, contraband, smuggled, anyway, bottle · request, trade, question |
| event\_say · 16 | e.message:findi("contraband") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/northkarana/Guard_Shilster.lua#L17) Don't, Blackburrow, Stout, considered, contraband, already, exactly, selling · trade |
| event\_say · 18 | e.message:findi("antonius") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/northkarana/Guard_Shilster.lua#L19) clueless, swimming, dwarven, froglok, longer |
| event\_trade · 26 | gold 5 | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/northkarana/Guard_Shilster.lua#L27) caught, didn't, sport • Faction Corrupt Qeynos Guards #230 1 • Faction Guards of Qeynos #262 -1 • Faction Kane Bayle #273 1 • Faction Circle of Unseen Hands #223 1 • Faction Bloodsabers #221 1 • QuestReward Black Burrow Stout #13107 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02613

**Innkeep James** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/northkarana/Innkeep_James.lua)

NPC candidates 13074

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/northkarana/Innkeep_James.lua#L3) You'll, stocked, welcome, normal, plague, things · greeting · variable |
| event\_trade · 10 | Full Muffin Crate #1839 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/northkarana/Innkeep_James.lua#L11) Karana, gratitude, together, deepest, muffins, payment • Faction Merchants of Qeynos #291 2 • Faction Circle of Unseen Hands #223 -1 • Faction Antonius Bayle #219 1 • Faction Coalition of Tradefolk #229 1 • Faction Guards of Qeynos #262 1 • QuestReward gold math.random(5,8) · exp 500 |
| event\_trade · 18 | Bag of Bread Loaves #1838 | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/northkarana/Innkeep_James.lua#L19) finally, payment, shelves, bread, fresh · standing • Faction Merchants of Qeynos #291 4 • Faction Circle of Unseen Hands #223 -1 • Faction Antonius Bayle #219 1 • Faction Coalition of Tradefolk #229 1 • Faction Guards of Qeynos #262 1 • QuestReward gold math.random(5,8) · platinum math.random(1,2) · exp 500 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02614

**Mrysila** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/northkarana/Mrysila.lua)

NPC candidates 13067

**Inputs** · hail / concordance of research / interested

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 10>11 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= 0 | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/northkarana/Mrysila.lua#L12) \[Concordance of Research\] · Mrysila, Concordance, Research, custodian |
| event\_say · 10>13 | e.message:findi("hail") → otherwise | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/northkarana/Mrysila.lua#L14) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 16>17 | e.message:findi("concordance of research") → player:GetFactionValue(NPC) \>= 0 | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/northkarana/Mrysila.lua#L18) \[interested\] · Concordance, Research, Runes, researching, interested, research', academia, volumes |
| event\_say · 16>19 | e.message:findi("concordance of research") → otherwise | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/northkarana/Mrysila.lua#L20) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 22>23 | e.message:findi("interested") → player:GetFactionValue(NPC) \>= 0 | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/northkarana/Mrysila.lua#L24) Runes, Research, Concordance, lightstone, research', whichever, greater, several · request |
| event\_say · 22>25 | e.message:findi("interested") → otherwise | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/northkarana/Mrysila.lua#L26) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_trade · 36 | player:GetFactionValue(NPC) \>= 0 and (ls \> 0) | [L38 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/northkarana/Mrysila.lua#L38) Runes, Research, lightstone, research', copy · gratitude, question • QuestReward pool Runes and Research Volume I #18175 \| Runes and Research Volume II #18176 · XP 10000 · coin 0c 0s 0g 0p |
| event\_trade · 44 | player:GetFactionValue(NPC) \>= 0 and (gls \> 0) | [L46 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/northkarana/Mrysila.lua#L46) Concordance, Research, lightstone, research', greater · gratitude, question • QuestReward Concordance of Research #17504 · XP 10000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02615

**Nul Aleswiller** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/northkarana/Nul_Aleswiller.lua)

NPC candidates 13065

**Inputs** · hail / fangbreaker / werewolves \| lycanthrope \| werewolf / karana / kaladim

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/northkarana/Nul_Aleswiller.lua#L3) \[Fangbreakers / people of the Plains of Karana / lycanthropes / werewolves\] · Fangbreakers, Plains, Karana, lycanthropes, particularly, werewolves, employed, homeland · greeting, question · variable |
| event\_say · 4 | e.message:findi("fangbreaker") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/northkarana/Nul_Aleswiller.lua#L5) \[lycanthrope\] · Fangbreakers, Norrath, Fixxin, Cory, Bunu, spellslinger, lycanthrope, greatest, healthy, hunters |
| event\_say · 6 | e.message:findi("werewolves") or e.message:findi("lycanthrope") or e.message:findi("werewolf") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/northkarana/Nul_Aleswiller.lua#L7) Lycanthropes, Erudites, barbarians, transforms, werewolves, peasants, ravenous · warning |
| event\_say · 8 | e.message:findi("karana") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/northkarana/Nul_Aleswiller.lua#L9) Plains, Karana, different, farmers, humans, mainly, people |
| event\_say · 10 | e.message:findi("kaladim") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/northkarana/Nul_Aleswiller.lua#L11) \[Plains of Karana\] · Kaladim, Faydwer, Plains, Karana, stronghold, dwarven, years, born, home |

## T02616

**Romella** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/northkarana/Romella.lua)

NPC candidates 13069

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/northkarana/Romella.lua#L3) traveler, magical, provide, weapons, welcome · directions, greeting |

## T02617

**Watchman Dexlin** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/northkarana/Watchman_Dexlin.lua)

NPC candidates 13112

**Inputs** · hail / pesky skeletons / brave fighter

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3>4 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= 100 | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/northkarana/Watchman_Dexlin.lua#L5) \[pesky skeletons\] · Most, residents, skeletons, tolerate, someone, gnomes · directions, standing |
| event\_say · 3>6 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= 0 | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/northkarana/Watchman_Dexlin.lua#L7) Gemchoppers, Anon, ak'anon, deeds, trust, done, hear · standing |
| event\_say · 3>8 | e.message:findi("hail") → otherwise | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/northkarana/Watchman_Dexlin.lua#L9) Anon, Begone, allegiance, knowledge, approach, ak'anon, servant · standing |
| event\_say · 11>12 | e.message:findi("pesky skeletons") → player:GetFactionValue(NPC) \>= 100 | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/northkarana/Watchman_Dexlin.lua#L13) \[brave fighter\] · Gemchoppers, Anon's, Antonica, necromancers, ak'anon's, pocketful, practiced, skeletons · directions |
| event\_say · 11>14 | e.message:findi("pesky skeletons") → player:GetFactionValue(NPC) \>= 0 | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/northkarana/Watchman_Dexlin.lua#L15) Gemchoppers, Anon, ak'anon, deeds, trust, done, hear · standing |
| event\_say · 11>16 | e.message:findi("pesky skeletons") → otherwise | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/northkarana/Watchman_Dexlin.lua#L17) Anon, Begone, allegiance, knowledge, approach, ak'anon, servant · standing |
| event\_say · 19>20 | e.message:findi("brave fighter") → player:GetFactionValue(NPC) \>= 100 | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/northkarana/Watchman_Dexlin.lua#L21) Fill, matters, remains, suffice, depart, exists · request, directions • SummonCursorItem empty Tin Box #17986 • Faction Gem Choppers #255 -10 • set\_timer "spawns", 10000 |
| event\_say · 19>25 | e.message:findi("brave fighter") → player:GetFactionValue(NPC) \>= 0 | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/northkarana/Watchman_Dexlin.lua#L26) Gemchoppers, Anon, ak'anon, deeds, trust, done, hear · standing |
| event\_say · 19>27 | e.message:findi("brave fighter") → otherwise | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/northkarana/Watchman_Dexlin.lua#L28) Anon, Begone, allegiance, knowledge, approach, ak'anon, servant · standing |
| event\_trade · 36 | player:GetFactionValue(NPC) \>= 100 and Box Full of Tiny Bones #12376 | [L37 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/northkarana/Watchman_Dexlin.lua#L37) Work, Unfortunately, Lord, Jenork, Gem, Choppers, Farewell, investigate, ak'anon, deliver, matters, friend · request, gratitude • Faction Gem Choppers #255 10 • Faction Merchants of Ak\`Anon #288 2 • Faction King Ak\`Anon #333 2 • Faction Dark Reflection #238 -2 • Faction Clan Grikbar #1604 -1 • QuestReward Box of Undead Brownie Bones #12378 · XP 10000 · coin 0c 0s 0g 0p • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_timer · 50 | e.timer == "spawns" | spawn2 a\_tiny\_skeleton · 13120, 4, 0, -1839, 829, 18, 0 • spawn2 a\_tiny\_skeleton · 13120, 4, 0, -2149, 10351, 18, 0 • spawn2 a\_tiny\_skeleton · 13120, 4, 0, -1713, 1075, 17, 0 • spawn2 a\_tiny\_skeleton · 13120, 4, 0, -1690, 363, -7, 0 • spawn2 a\_tiny\_skeleton · 13120, 4, 0, -2604, 222, -44, 0 • stop\_timer "spawns" |

## T02621

**withered treant** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/northkarana/withered_treant.lua)

NPC candidates 13274

**Inputs** · hail / dark god / sickness

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/northkarana/withered_treant.lua#L3) Throughout, Agents, afflicted, blackened, creatures, happening, sickness |
| event\_say · 4 | e.message:findi("dark god") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/northkarana/withered_treant.lua#L5) Around, Few, pestilence, recognize, sickness, believe, bringer · request |
| event\_say · 6 | e.message:findi("sickness") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/northkarana/withered_treant.lua#L7) Tunare, Karana, Somewhere, Three, corruption, mountains, building, darkness, mountain · request, directions |
| event\_trade · 14 | Chunk of Tundra #20690 + Clean Lakewater #20689 + Ancient Rock #20688 | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/northkarana/withered_treant.lua#L15) Corruption, Flow, Karana's, interrupt, somewhere, cleansed, between, quickly • QuestReward Warm Pulsing Treant Heart #20695 · XP 0 · coin 0c 0s 0g 0p • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02618

**Xanuusus** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/northkarana/Xanuusus.lua)

NPC candidates 13061

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/northkarana/Xanuusus.lua#L6) Xanuusus, Stormreapers, branches, beneath, welcome, mighty, small · greeting |
| event\_trade · 13 | Refined Mithril Blade #20483 + Shattered Emerald of Corruption #20484 | [L14 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/northkarana/Xanuusus.lua#L14) Thus, Innoruuk, Through, Continue, corruption, remembered, channels, creature, nature's • QuestReward Earthcaller #20488 · XP 2500000 · coin 0c 0s 0g 0p |
| event\_trade · 16 | Cleansed Spirit of Kunark #20699 + Cleansed Spirit of Faydwer #20697 + Cleansed Spirit of Antonica #20698 + Elaborate Scimitar #20440 | [L17 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/northkarana/Xanuusus.lua#L17) Through, corruption, dedication, blessings, continue, possible · request · variable • QuestReward Nature Walker's Scimitar #20490 · XP 2500000 · coin 0c 0s 0g 0p |
| event\_trade · 19 | player:GetFactionValue(NPC) \>= 100 and Case of Jumjum Juice #13411 | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/northkarana/Xanuusus.lua#L20) Heh, Excellent, Tagglefoots, longing, trouble, jumjum, fresh, juice · request, gratitude • QuestReward pool Carrot #13977 \| Fishing Pole #13100 \| Pine Needles #13083 · XP 500 · coin 0c 1s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02619

**Zahal the Vile** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/northkarana/Zahal_the_Vile.lua)

NPC candidates 13006, 13078

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | unique\_spawn #Regis\_the\_Reverent · 13042, 0, 0, -1560, 1450, 50, 125.5 |

