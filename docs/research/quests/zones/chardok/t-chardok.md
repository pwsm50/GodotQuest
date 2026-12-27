# Chardok · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[A mix](#t00469) · [a Reanimated Berserker](#t00482) · [a Reanimated Champion](#t00483) · [Clanging sounds](#t00470) · [Herald Telcha](#t00471) · [Historian Silren Di-zok](#t00468) · [Niblek](#t00472) · [Queen Velazul Di-zok](#t00473) · [The clang](#t00474) · [The cries](#t00475) · [The earth](#t00476) · [The musty](#t00477) · [The sounds](#t00478) · [The stench](#t00479) · [The thick](#t00480) · [Your feet splash](#t00481)

## T00469

**A mix** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/chardok/A_mix.lua)

NPC candidates 103210

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 25, xloc + 25, yloc - 25, yloc + 25, zloc - 3, zloc + 6 |
| event\_enter · - | — | [L9 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/chardok/A_mix.lua#L9) heavily, sulfur, hangs, dust |
| event\_enter · - | — | depop\_with\_timer |

## T00482

**a Reanimated Berserker** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/chardok/a_Reanimated_Berserker_.lua)

NPC candidates 103093

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 900000 |
| event\_timer · - | — | depop |

## T00483

**a Reanimated Champion** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/chardok/a_Reanimated_Champion_.lua)

NPC candidates 103144

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 900000 |
| event\_timer · - | — | depop |

## T00470

**Clanging sounds** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/chardok/Clanging_sounds.lua)

NPC candidates 103196

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 25, xloc + 25, yloc - 25, yloc + 25, zloc - 3, zloc + 6 |
| event\_enter · - | — | [L9 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/chardok/Clanging_sounds.lua#L9) striking, tunnel, metal, stone, echo |
| event\_enter · - | — | depop\_with\_timer |

## T00471

**Herald Telcha** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/chardok/Herald_Telcha.lua)

NPC candidates 103027

**Inputs** · hail / aid / cause / token / serve the sarnak

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/chardok/Herald_Telcha.lua#L6) \[aid\] · Sarnak, Experience, Lord, Overking, Bathezid, Telcha, Court, enlightenment, satisfaction, apprentice, sub-herald, training · greeting, question |
| event\_say · 7 | e.message:findi("aid") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/chardok/Herald_Telcha.lua#L8) \[cause\] · Noble, chit-chat, ignorance, pathetic, valuable, yourself · standing |
| event\_say · 9 | e.message:findi("cause") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/chardok/Herald_Telcha.lua#L10) \[tokens\] · Ooh, Droga, Slay, Mountain, Death, Clan, Dizok, previously, stronghold, existance, standing, warriors · request, hunt, directions, standing, conflict |
| event\_say · 11 | e.message:findi("token") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/chardok/Herald_Telcha.lua#L12) 2, Mountain, Death, Sarnak, destruction, superiors, directly, efforts, mineral · request, directions, gratitude, standing, conflict |
| event\_say · 13>14 | e.message:findi("serve the sarnak") → player:GetFaction(NPC) \> 3 | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/chardok/Herald_Telcha.lua#L15) Away, Dizok, Overking, Advance, servants, soldiers, yourself, enemies, slaying · standing |
| event\_say · 13>16 | e.message:findi("serve the sarnak") → player:GetFaction(NPC) == 3 | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/chardok/Herald_Telcha.lua#L17) Sarnak, Collective, Dizok, Masters, service, return, reward, done, ring · request, gratitude |
| event\_say · 13>18 | e.message:findi("serve the sarnak") → (player:GetFaction(NPC) \< 3) and (player.Level \< 50) | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/chardok/Herald_Telcha.lua#L19) You've, Signet, experienced, di'zok, served, world, young |
| event\_say · 13>20 | e.message:findi("serve the sarnak") → (player:GetFaction(NPC) \< 3) and (player.Level\> 49) | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/chardok/Herald_Telcha.lua#L21) Indeed, Walk, Continue, Drogan, Warlord, Skargus, Sarnak, increase, efforts, goblins, greater, rewards · request • SummonCursorItem Di'zok Signet of Service #5728 |
| event\_trade · 29 | (player:GetFaction(NPC) \<= 1) and Head of Skargus #6476 + Di'zok Signet of Service #5728 | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/chardok/Herald_Telcha.lua#L30) Sarnak, Hmm, Guards, Haha, impressed, notworthy, exchange, promised, servants • Faction Brood of Di\`Zok #451 500 • Faction Sarnak Collective #307 500 • Faction Goblins of Mountain Death #259 -200 • delete\_global "RegalBandBathezid" • QuestReward Regal band of Bathezid #5727 + Di'zok Signet of Service #5728 · exp 50000 |
| event\_trade · 37 | (player:GetFaction(NPC) \<= 1) and Regal band of Bathezid #5727 | QuestReward Regal band of Bathezid #5727 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 39>42 | otherwise → salt \> 0 | [L44 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/chardok/Herald_Telcha.lua#L44) Mountain, Death, Mineral, Salts, Overkings, Fetch, excellent, masters, servant, highly, minion · request, directions, conflict • Faction Brood of Di\`Zok #451 3 • Faction Sarnak Collective #307 3 • Faction Goblins of Mountain Death #259 -1 • QuestReward exp 500 |
| event\_trade · 39>53 | otherwise → skin \> 0 | [L55 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/chardok/Herald_Telcha.lua#L55) Green, Goblin, Skin, continue, masters, indeed, return, skins · request, directions • Faction Brood of Di\`Zok #451 3 • Faction Sarnak Collective #307 3 • Faction Goblins of Mountain Death #259 -1 • QuestReward exp 500 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00468

**Historian Silren Di-zok** · trade, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/chardok/%23Historian_Silren_Di-zok.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 2 | e.signal == 1 | AddItem ? #67030 · 1 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00472

**Niblek** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/chardok/Niblek.lua)

NPC candidates 103125

**Inputs** · hail / treasure / jewelry

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/chardok/Niblek.lua#L4) Niblek, treasures, trade, walls · directions, question |
| event\_say · 5 | e.message:findi("treasure") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/chardok/Niblek.lua#L6) Niblek, probably, jewelry, piece, power · directions |
| event\_say · 7 | e.message:findi("jewelry") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/chardok/Niblek.lua#L8) Niblek, sapphire, black, likes, shiny, tings · request |
| event\_trade · 14 | Black Sapphire #10036 + Ruby #10035 | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/chardok/Niblek.lua#L15) necklace, broken, happy, shiny, tings · request • QuestReward Piece of a medallion #19964 · XP 1000 · coin 0c 0s 0g 0p |

## T00473

**Queen Velazul Di-zok** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/chardok/Queen_Velazul_Di-zok.lua)

NPC candidates 103055

**Inputs** · hail / service / additional components

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3>4 | player:GetFaction(NPC) \<= 1 → e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/chardok/Queen_Velazul_Di-zok.lua#L5) \[service\] · Dizok, especially, handsomely, generous, striving, themself · gratitude, greeting |
| event\_say · 3>6 | player:GetFaction(NPC) \<= 1 → e.message:findi("service") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/chardok/Queen_Velazul_Di-zok.lua#L7) \[additional components\] · Gather, Charasis, Urn, additional, broodlings, components, journey, require · request, directions, standing |
| event\_say · 3>8 | player:GetFaction(NPC) \<= 1 → e.message:findi("additional components") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/chardok/Queen_Velazul_Di-zok.lua#L9) Sebilis, Sinew, Urn, Regal, Band, Bathezid, broodlings, portion, service, dragon, fallen · request, gratitude, standing |
| event\_trade · 19 | player:GetFaction(NPC) \<= 1 and Spirit Wracked Urn #6477 + Undead Dragon Sinew #6478 + Regal band of Bathezid #5727 | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/chardok/Queen_Velazul_Di-zok.lua#L20) Amazing, impossible, returned, trophies, against, minion · gratitude, standing • Faction Brood of Di\`Zok #451 3 • Faction Sarnak Collective #307 3 • Faction Goblins of Mountain Death #259 -1 • QuestReward Spirit Wracked Cord #5723 + Regal band of Bathezid #5727 · exp 100000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00474

**The clang** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/chardok/The_clang.lua)

NPC candidates 103161

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 25, xloc + 25, yloc - 25, yloc + 25, zloc - 3, zloc + 6 |
| event\_enter · - | — | [L9 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/chardok/The_clang.lua#L9) constant, shovels, above, crack, heard |
| event\_enter · - | — | depop\_with\_timer |

## T00475

**The cries** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/chardok/The_cries.lua)

NPC candidates 103160

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 25, xloc + 25, yloc - 25, yloc + 25, zloc - 3, zloc + 6 |
| event\_enter · - | — | [L9 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/chardok/The_cries.lua#L9) slaves, dusty, halls, echo |
| event\_enter · - | — | depop\_with\_timer |

## T00476

**The earth** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/chardok/The_earth.lua)

NPC candidates 103178

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 45, xloc + 45, yloc - 45, yloc + 45, zloc - 3, zloc + 6 |
| event\_enter · - | — | [L9 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/chardok/The_earth.lua#L9) erupts, feet |
| event\_enter · - | — | spawn2 eq.ChooseRandom(103158,103158,103159), 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_enter · - | — | depop\_with\_timer |

## T00477

**The musty** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/chardok/The_musty.lua)

NPC candidates 103168

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 25, xloc + 25, yloc - 25, yloc + 25, zloc - 3, zloc + 6 |
| event\_enter · - | — | [L9 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/chardok/The_musty.lua#L9) tunnels, below, labor, scent, sweat |
| event\_enter · - | — | depop\_with\_timer |

## T00478

**The sounds** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/chardok/The_sounds.lua)

NPC candidates 103176

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 25, xloc + 25, yloc - 25, yloc + 25, zloc - 3, zloc + 6 |
| event\_enter · - | — | [L9 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/chardok/The_sounds.lua#L9) chains, rattle, above, below, labor |
| event\_enter · - | — | depop\_with\_timer |

## T00479

**The stench** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/chardok/The_stench.lua)

NPC candidates 103187

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 25, xloc + 25, yloc - 25, yloc + 25, zloc - 3, zloc + 6 |
| event\_enter · - | — | [L9 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/chardok/The_stench.lua#L9) overpowers, decaying, freshly, senses, turned |
| event\_enter · - | — | depop\_with\_timer |

## T00480

**The thick** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/chardok/The_thick.lua)

NPC candidates 103174

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 25, xloc + 25, yloc - 25, yloc + 25, zloc - 3, zloc + 6 |
| event\_enter · - | — | [L9 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/chardok/The_thick.lua#L9) beginning, nostrils, throat, clog, dust |
| event\_enter · - | — | depop\_with\_timer |

## T00481

**Your feet splash** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/chardok/Your_feet_splash.lua)

NPC candidates 103213

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 25, xloc + 25, yloc - 25, yloc + 25, zloc - 3, zloc + 6 |
| event\_enter · - | — | [L9 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/chardok/Your_feet_splash.lua#L9) puddles, shallow, along, walk |
| event\_enter · - | — | depop\_with\_timer |

