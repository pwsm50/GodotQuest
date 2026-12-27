# Chardok · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[A mix](#i00852) · [Clanging sounds](#i00853) · [Herald Telcha](#i00854) · [Niblek](#i00855) · [Queen Velazul Di-zok](#i00856) · [Tani Cogswin](#i00851) · [The clang](#i00857) · [The cries](#i00858) · [The earth](#i00859) · [The musty](#i00860) · [The sounds](#i00861) · [The stench](#i00862) · [The thick](#i00863) · [Your feet splash](#i00864)

## I00852

**A mix** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/chardok/A_mix.lua)

NPC candidates 103210

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/chardok/A_mix.lua#L3) heavily, sulfur, hangs, dust • depop\_with\_timer |

## I00853

**Clanging sounds** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/chardok/Clanging_sounds.lua)

NPC candidates 103196

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/chardok/Clanging_sounds.lua#L3) striking, tunnel, metal, stone, echo • depop\_with\_timer |

## I00854

**Herald Telcha** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/chardok/Herald_Telcha.lua)

NPC candidates 103027

**Inputs** · hail / aid / cause / token / serve the sarnak

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| sarnak\_faction · - | — | Faction Brood of Di\`Zok #451 amount |
| sarnak\_faction · - | — | Faction Sarnak Collective #307 amount |
| sarnak\_faction · - | — | Faction Goblins of Mountain Death #259 goblin\_amount |
| event\_say · 16 | e.message:findi("hail") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/chardok/Herald_Telcha.lua#L17) \[aid\] · Sarnak, Experience, Lord, Overking, Bathezid, Telcha, Court, enlightenment, satisfaction, apprentice, sub-herald, training · greeting, question |
| event\_say · 18 | e.message:findi("aid") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/chardok/Herald_Telcha.lua#L19) \[cause\] · Noble, chit-chat, ignorance, pathetic, valuable, yourself · standing |
| event\_say · 20 | e.message:findi("cause") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/chardok/Herald_Telcha.lua#L21) \[tokens\] · Ooh, Droga, Slay, Mountain, Death, Clan, Dizok, previously, stronghold, existance, standing, warriors · request, hunt, directions, standing, conflict |
| event\_say · 22 | e.message:findi("token") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/chardok/Herald_Telcha.lua#L23) 2, Mountain, Death, Sarnak, destruction, superiors, directly, efforts, mineral · request, directions, gratitude, standing, conflict |
| event\_say · 24 | e.message:findi("serve the sarnak") and eligible\_for\_first\_ring(e) | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/chardok/Herald_Telcha.lua#L25) Indeed, Walk, Continue, Drogan, Warlord, Skargus, Sarnak, increase, efforts, goblins, greater, rewards · request • SummonItem Di'zok Signet of Service #5728 |
| event\_say · 27>29 | e.message:findi("serve the sarnak") → faction \> 4 | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/chardok/Herald_Telcha.lua#L30) Away, Dizok, Overking, Advance, servants, soldiers, yourself, enemies, slaying · standing |
| event\_say · 27>31 | e.message:findi("serve the sarnak") → faction \> 2 | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/chardok/Herald_Telcha.lua#L32) Sarnak, Collective, Dizok, Masters, service, return, reward, done, ring · request, gratitude |
| event\_say · 27>33 | e.message:findi("serve the sarnak") → otherwise | [L34 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/chardok/Herald_Telcha.lua#L34) You've, Signet, experienced, di'zok, served, world, young |
| event\_trade · 41 | Mt. Death Mineral Salts #16972 + Mt. Death Mineral Salts #16972 | [L42 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/chardok/Herald_Telcha.lua#L42) Mountain, Death, Mineral, Salts, Overkings, Fetch, excellent, masters, servant, highly, minion · request, directions, conflict • sarnak\_faction sarnak\_faction e, 3, -1 • AddEXP 1000 |
| event\_trade · 45 | Green Goblin Skin #22135 | [L46 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/chardok/Herald_Telcha.lua#L46) Green, Goblin, Skin, continue, masters, indeed, return, skins · request, directions • sarnak\_faction sarnak\_faction e, 3, -1 • AddEXP 1000 |
| event\_trade · 49 | Head of Skargus #6476 + Di'zok Signet of Service #5728 | [L50 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/chardok/Herald_Telcha.lua#L50) Sarnak, Hmm, notworthy, servants, amongst, indeed, killed • [L51 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/chardok/Herald_Telcha.lua#L51) Guards, Haha, impressed, exchange, promised, efforts, service • sarnak\_faction sarnak\_faction e, 500, -200 • AddEXP 50000 • SummonItem Regal Band of Bathezid #5727 • delete\_global "RegalBandBathezid" |
| event\_trade · 56 | Regal Band of Bathezid #5727 | SummonItem Regal Band of Bathezid #5727 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00855

**Niblek** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/chardok/Niblek.lua)

NPC candidates 103125

**Inputs** · hail / treasures / want

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/chardok/Niblek.lua#L7) Niblek, treasures, trade, walls · directions, question |
| event\_say · 8 | e.message:findi("treasures") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/chardok/Niblek.lua#L9) Niblek, probably, jewelry, piece, power · directions |
| event\_say · 10 | e.message:findi("want") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/chardok/Niblek.lua#L11) Niblek, sapphire, black, likes, shiny, tings · request |
| event\_trade · 17 | Black Sapphire #10036 + Ruby #10035 | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/chardok/Niblek.lua#L18) necklace, broken, happy, shiny, tings · request • SummonItem Piece of a medallion #19964 • AddEXP 1000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00856

**Queen Velazul Di-zok** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/chardok/Queen_Velazul_Di-zok.lua)

NPC candidates 103055

**Inputs** · hail / service / additional components

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/chardok/Queen_Velazul_Di-zok.lua#L8) \[service\] · Dizok, especially, handsomely, generous, striving, themself · gratitude, greeting |
| event\_say · 9>10 | e.message:findi("service") → player:GetFaction(NPC) \> 1 | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/chardok/Queen_Velazul_Di-zok.lua#L11) worthy · standing |
| event\_say · 9>12 | e.message:findi("service") → otherwise | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/chardok/Queen_Velazul_Di-zok.lua#L13) \[additional components\] · Gather, Charasis, Urn, additional, broodlings, components, journey, require · request, directions, standing |
| event\_say · 15>16 | e.message:findi("additional components") → player:GetFaction(NPC) \> 1 | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/chardok/Queen_Velazul_Di-zok.lua#L17) worthy · standing |
| event\_say · 15>18 | e.message:findi("additional components") → otherwise | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/chardok/Queen_Velazul_Di-zok.lua#L19) Sebilis, Sinew, Urn, Regal, Band, Bathezid, broodlings, portion, service, dragon, fallen · request, gratitude, standing |
| event\_trade · 26 | Spirit Wracked Urn #6477 + Undead Dragon Sinew #6478 + Regal Band of Bathezid #5727 |  |
| event\_trade · 26>27 | Spirit Wracked Urn #6477 + Undead Dragon Sinew #6478 + Regal Band of Bathezid #5727 → player:GetFaction(NPC) \> 1 | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/chardok/Queen_Velazul_Di-zok.lua#L28) worthy · standing • SummonItem Spirit Wracked Urn #6477 • SummonItem Undead Dragon Sinew #6478 • SummonItem Regal Band of Bathezid #5727 |
| event\_trade · 26>32 | Spirit Wracked Urn #6477 + Undead Dragon Sinew #6478 + Regal Band of Bathezid #5727 → otherwise | [L33 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/chardok/Queen_Velazul_Di-zok.lua#L33) Amazing, impossible, returned, trophies, against, minion · gratitude, standing • SummonItem Regal Band of Bathezid #5727 • SummonItem Spirit Wracked Cord #5723 • AddEXP 100000 • Faction Brood of Di\`Zok #451 3 • Faction Sarnak Collective #307 3 • Faction Goblins of Mountain Death #259 -1 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00851

**Tani Cogswin** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/chardok/%2523Tani_Cogswin.lua)

Empty file. No dialogue inferred.

## I00857

**The clang** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/chardok/The_clang.lua)

NPC candidates 103207

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/chardok/The_clang.lua#L3) constant, shovels, above, crack, heard • depop\_with\_timer |

## I00858

**The cries** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/chardok/The_cries.lua)

NPC candidates 103202

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/chardok/The_cries.lua#L3) slaves, dusty, halls, echo • depop\_with\_timer |

## I00859

**The earth** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/chardok/The_earth.lua)

NPC candidates 103178

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity NPC.X - 30, NPC.X + 30, NPC.Y - 30, NPC.Y + 30 |
| event\_enter · - | — | [L6 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/chardok/The_earth.lua#L6) erupts, feet |
| event\_enter · - | — | spawn2 a\_Reanimated\_Berserker · 103093, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 |
| event\_enter · - | — | depop\_with\_timer |

## I00860

**The musty** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/chardok/The_musty.lua)

NPC candidates 103168

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/chardok/The_musty.lua#L3) tunnels, below, labor, scent, sweat • depop\_with\_timer |

## I00861

**The sounds** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/chardok/The_sounds.lua)

NPC candidates 103176

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/chardok/The_sounds.lua#L3) chains, rattle, above, below, labor • depop\_with\_timer |

## I00862

**The stench** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/chardok/The_stench.lua)

NPC candidates 103187

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/chardok/The_stench.lua#L3) overpowers, decaying, freshly, senses, turned • depop\_with\_timer |

## I00863

**The thick** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/chardok/The_thick.lua)

NPC candidates 103174

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/chardok/The_thick.lua#L3) beginning, nostrils, throat, clog, dust • depop\_with\_timer |

## I00864

**Your feet splash** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/chardok/Your_feet_splash.lua)

NPC candidates 103213

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/chardok/Your_feet_splash.lua#L3) puddles, shallow, along, walk • depop\_with\_timer |

