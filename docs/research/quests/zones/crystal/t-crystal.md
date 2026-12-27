# Crystal Caverns · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a geonid](#t00583) · [Captain Dunstan Coldheart](#t00563) · [Cassia Gemshard](#t00564) · [Derron Coldmist](#t00565) · [Flint Velweaver](#t00566) · [Ghost of Burdael](#t00567) · [Guard Evercold](#t00568) · [Guard Grabadin](#t00569) · [Guard Hollander](#t00570) · [Guard Justik](#t00571) · [Guard Kevin](#t00572) · [Guard Kithon](#t00573) · [Guard Kristen](#t00574) · [Guard Slacey](#t00575) · [Guard Solistak](#t00576) · [Historian Baenek](#t00577) · [Nadalia Coldmist](#t00578) · [Scout Grandan](#t00579) · [Soren Coldheart](#t00580) · [Tacy MistHeart](#t00581) · [Vevina Velweaver](#t00582)

## T00583

**a geonid** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crystal/a_geonid.lua)

NPC candidates 121013, 121067

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 4 | Velium Focus #1693 | [L5 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crystal/a_geonid.lua#L5) Eat, importance, creatures, knowledge, recognize, anything • Faction Geonid Collective #458 10 • QuestReward Velium Focus #1701 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00563

**Captain Dunstan Coldheart** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crystal/Captain_Dunstan_Coldheart.lua)

NPC candidates 121038

**Inputs** · hail / stay / passing / burdael / end

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crystal/Captain_Dunstan_Coldheart.lua#L3) stranger, passing, parts, stay, wish · greeting, question |
| event\_say · 4 | e.message:findi("stay") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crystal/Captain_Dunstan_Coldheart.lua#L5) Froststone, Everyone, Don't, important, monsters, overrun, welfare, forget · question |
| event\_say · 6 | e.message:findi("passing") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crystal/Captain_Dunstan_Coldheart.lua#L7) Fine, Begone, outsider, dally, keep · standing |
| event\_say · 8 | e.message:findi("burdael") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crystal/Captain_Dunstan_Coldheart.lua#L9) Burdael, Clan, Flying, Axe, Krom, Zek, Apparently, Dragon, courageous, challenge, believe, however, meeting · question |
| event\_say · 10 | e.message:findi("end") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crystal/Captain_Dunstan_Coldheart.lua#L11) Onyxbrand, Most, Historian, Burdael's, adventures, expedition, gradually, overgrown, monsters · request |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00564

**Cassia Gemshard** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crystal/Cassia_Gemshard.lua)

NPC candidates 121045

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crystal/Cassia_Gemshard.lua#L3) Gorr, disgusting, ferocious, beasts, coming, filthy |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00565

**Derron Coldmist** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crystal/Derron_Coldmist.lua)

NPC candidates 121077

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crystal/Derron_Coldmist.lua#L3) Dain's, whatever, wondered, always, became, group · greeting, question |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00566

**Flint Velweaver** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crystal/Flint_Velweaver.lua)

NPC candidates 121040

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crystal/Flint_Velweaver.lua#L3) Dain, persevere, tedious, wanted, miner, it's |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00567

**Ghost of Burdael** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crystal/Ghost_of_Burdael.lua)

NPC candidates 121015

**Inputs** · hail / Yiond \| gurintop

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 600000 |
| event\_say · 6 | e.message:findi("hail") | [L7 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crystal/Ghost_of_Burdael.lua#L7) Hgidf, Hsdh, Frundlpap, Woha, Yiond, iiongio, shafoin, unknown, tongue, jsjsi · question |
| event\_say · 8 | e.message:findi("Yiond") or e.message:findi("gurintop") | [L9 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crystal/Ghost_of_Burdael.lua#L9) Yiond, Yohodfnon, Yexsf, Pliuhghtn, ganferdefli, asfsdfupoi, quetsrrop, gurintop, sahbfnfn · question |
| event\_timer · - | — | depop |

## T00568

**Guard Evercold** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crystal/Guard_Evercold.lua)

NPC candidates 121026

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crystal/Guard_Evercold.lua#L3) Ello, Evercold, Gemshard, Slacey, business, partner, gettin, lookin, mighty · variable • signal Guard\_Slacey · 121027, 1 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00569

**Guard Grabadin** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crystal/Guard_Grabadin.lua)

NPC candidates 121019

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crystal/Guard_Grabadin.lua#L3) anything, isn't, quick, task · request, question · variable |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00570

**Guard Hollander** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crystal/Guard_Hollander.lua)

NPC candidates 121018

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crystal/Guard_Hollander.lua#L3) Captain, finding, problem, bones, check, chill · question |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00571

**Guard Justik** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crystal/Guard_Justik.lua)

NPC candidates 121041

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crystal/Guard_Justik.lua#L3) Halt, Identify, yourself |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00572

**Guard Kevin** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crystal/Guard_Kevin.lua)

NPC candidates 121039

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crystal/Guard_Kevin.lua#L3) Another, Either, Gorr, powerful, stealthy, keeping, visitor, graces |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00573

**Guard Kithon** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crystal/Guard_Kithon.lua)

NPC candidates 121030

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crystal/Guard_Kithon.lua#L3) Sorry, Been, starting, tunnels, working, bridge, broken · request |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00574

**Guard Kristen** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crystal/Guard_Kristen.lua)

NPC candidates 121028

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crystal/Guard_Kristen.lua#L3) Froststone, Coldain, stronghold, ourselves, another, visitor, looks |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00575

**Guard Slacey** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crystal/Guard_Slacey.lua)

NPC candidates 121027

**Inputs** · hail / close

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crystal/Guard_Slacey.lua#L3) Shhh, listen, close, hear · question |
| event\_say · 4 | e.message:findi("close") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crystal/Guard_Slacey.lua#L5) mean · question |
| event\_say · 4>6 | e.message:findi("close") → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(121026) | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crystal/Guard_Slacey.lua#L7) Slacey, Unless, Captain, visitors, course, talked, clue, down • [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crystal/Guard_Slacey.lua#L8) Evercold, Captain, understand, fully |
| event\_signal · - | — | [L14 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crystal/Guard_Slacey.lua#L14) Evercold, blushes, nice |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00576

**Guard Solistak** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crystal/Guard_Solistak.lua)

NPC candidates 121042

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crystal/Guard_Solistak.lua#L3) Halt, passageways, thinking, horrors, mindful, roaming |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00577

**Historian Baenek** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crystal/Historian_Baenek.lua)

NPC candidates 121035

**Inputs** · hail / history / beginning / colin / eastern waste / frost giant / days / place / chieftain / glight / ghost / last / creature

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crystal/Historian_Baenek.lua#L3) Brell, Froststone, Coldain, remaining, preserve, history, humble, listen · question |
| event\_say · 4 | e.message:findi("history") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crystal/Historian_Baenek.lua#L5) Shall, beginning, knowledge, power, start, seek · directions, question |
| event\_say · 6 | e.message:findi("beginning") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crystal/Historian_Baenek.lua#L7) \[Colin\] · Brell, Prexus, Colin, Dain, determination, encouragement, leadership, ancestors, explorers · directions, conflict |
| event\_say · 8 | e.message:findi("colin") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crystal/Historian_Baenek.lua#L9) \[Eastern Wastes\] · Prexus, Brell, Colin, Eastern, Wastes, eventually, battered, brethren, chilling, followed · directions |
| event\_say · 10 | e.message:findi("eastern waste") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crystal/Historian_Baenek.lua#L11) \[frost giants\] · Eastern, Wastes, Coldain, Through, Froststone, encountered, established, discovered, settlement, structures |
| event\_say · 12 | e.message:findi("frost giant") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crystal/Historian_Baenek.lua#L13) \[days\] · Coldain, Brell's, encountered, intelligent, settlement, behemoths, creation |
| event\_say · 14 | e.message:findi("days") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crystal/Historian_Baenek.lua#L15) \[place\] · Didn't, Colin, Dain, Brell, Coldain, volunteers, exemplary, mountains, ourselves, followed · directions, trade, question |
| event\_say · 16 | e.message:findi("place") | [L17 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crystal/Historian_Baenek.lua#L17) \[chieftain\] · Crystal, Caverns, Brell, Coldain, Glight, Snowchipper, Dain, Frostreaver, First, construction, immediately, surrounding, chieftain, presented |
| event\_say · 18 | e.message:findi("chieftain") | [L19 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crystal/Historian_Baenek.lua#L19) \[Glight\] · Slagd, Frozentoe, 250, Glight, Snowchipper, courageous, dispatched, penetrate, caverns, defense |
| event\_say · 20 | e.message:findi("glight") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crystal/Historian_Baenek.lua#L21) \[ghost / last\] · Glight, Glight's, Brell, Fall, Peace, self-sacrifice, passageways, passageway, remaining, somewhere |
| event\_say · 22 | e.message:findi("ghost") | [L23 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crystal/Historian_Baenek.lua#L23) Glight's, None, sometimes, slightly, caverns, shivers, wailing · conflict |
| event\_say · 24 | e.message:findi("last") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crystal/Historian_Baenek.lua#L25) \[creatures\] · Strange, Coldain, encountered, camouflage, throughout, abandoned, ancestors · standing, conflict |
| event\_say · 26 | e.message:findi("creature") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crystal/Historian_Baenek.lua#L27) Gorr, stalagterrors, discovered, understand, tentacles, presence · hunt |
| event\_trade · 34 | Worn Coldain Tome #18237 | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crystal/Historian_Baenek.lua#L35) Book, Grudges, Brell, Burdael, stalagterrors', sometimes, evidence, fearsome, ghostly · directions, gratitude · variable • Faction Citizens of Froststone #460 5 • QuestReward none · XP 1000 · coin 0c 0s 0g 0p • spawn2 Ghost\_of\_Burdael · 121015, 0, 0, -308, -151, -554, 0 • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00578

**Nadalia Coldmist** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crystal/Nadalia_Coldmist.lua)

NPC candidates 121080

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crystal/Nadalia_Coldmist.lua#L3) Froststone, Coldain, continent, remaining, crystal, mindful, welcome · greeting |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00579

**Scout Grandan** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crystal/Scout_Grandan.lua)

NPC candidates 121017

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crystal/Scout_Grandan.lua#L3) Congratulations, Froststone, Coldain, adventurer, everywhere, crawling, monsters, finding · greeting, question |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00580

**Soren Coldheart** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crystal/Soren_Coldheart.lua)

NPC candidates 121047

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crystal/Soren_Coldheart.lua#L3) imprisoned, grumbles, others, rather, caves |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00581

**Tacy MistHeart** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crystal/Tacy_MistHeart.lua)

NPC candidates 121079

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crystal/Tacy_MistHeart.lua#L3) almost, family, memory, others, leave · standing |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00582

**Vevina Velweaver** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crystal/Vevina_Velweaver.lua)

NPC candidates 121081

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/crystal/Vevina_Velweaver.lua#L3) Beware, horrors, deadly, within, caves, quite · warning, greeting · variable |
| event\_trade · - | — | return\_items NPC, player, e.trade |

