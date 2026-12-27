# Crystal Caverns · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a geonid](#i01084) · [Ghost of Burdael](#i01082) · [Historian Baenek](#i01083)

## I01084

**a geonid** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crystal/a_geonid.lua)

NPC candidates 121059, 121055, 121058, 121060, 121061, 121067

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 5 | Velium Focus #1693 | [L6 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crystal/a_geonid.lua#L6) Eat, importance, creatures, knowledge, recognize, anything • Faction Geonid Collective #458 10 • QuestReward Velium Focus #1701 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01082

**Ghost of Burdael** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crystal/Ghost_of_Burdael.lua)

NPC candidates 121088

**Inputs** · hail / Yiond \| gurintop

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 300000 |
| event\_say · 6 | e.message:findi("hail") | [L7 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crystal/Ghost_of_Burdael.lua#L7) Hgidf, Hsdh, Frundlpap, Woha, Yiond, iiongio, shafoin, unknown, tongue, jsjsi · question |
| event\_say · 8 | e.message:findi("Yiond") or e.message:findi("gurintop") | [L9 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crystal/Ghost_of_Burdael.lua#L9) Yiond, Yohodfnon, Yexsf, Pliuhghtn, ganferdefli, asfsdfupoi, quetsrrop, gurintop, sahbfnfn · question |
| event\_timer · 24 | e.timer == "depop" | stop\_timer "depop" • depop |

## I01083

**Historian Baenek** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crystal/Historian_Baenek.lua)

NPC candidates 121035

**Inputs** · hail / history / beginning / colin / eastern waste / frost giant / days / place / chieftain / glight / ghost / last / creature

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crystal/Historian_Baenek.lua#L4) Brell, Froststone, Coldain, remaining, preserve, history, humble, listen · question |
| event\_say · 5 | e.message:findi("history") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crystal/Historian_Baenek.lua#L6) Shall, beginning, knowledge, power, start, seek · directions, question |
| event\_say · 7 | e.message:findi("beginning") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crystal/Historian_Baenek.lua#L8) \[Colin\] · Brell, Prexus, Colin, Dain, determination, encouragement, leadership, ancestors, explorers · directions, conflict |
| event\_say · 9 | e.message:findi("colin") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crystal/Historian_Baenek.lua#L10) \[Eastern Wastes\] · Prexus, Brell, Colin, Eastern, Wastes, eventually, battered, brethren, chilling, followed · directions |
| event\_say · 11 | e.message:findi("eastern waste") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crystal/Historian_Baenek.lua#L12) \[frost giants\] · Eastern, Wastes, Coldain, Through, Froststone, encountered, established, discovered, settlement, structures |
| event\_say · 13 | e.message:findi("frost giant") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crystal/Historian_Baenek.lua#L14) \[days\] · Coldain, Brell's, encountered, intelligent, settlement, behemoths, creation |
| event\_say · 15 | e.message:findi("days") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crystal/Historian_Baenek.lua#L16) \[place\] · Didn't, Colin, Dain, Brell, Coldain, volunteers, exemplary, mountains, ourselves, followed · directions, trade, question |
| event\_say · 17 | e.message:findi("place") | [L18 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crystal/Historian_Baenek.lua#L18) \[chieftain\] · Crystal, Caverns, Brell, Coldain, Glight, Snowchipper, Dain, Frostreaver, First, construction, immediately, surrounding, chieftain, presented |
| event\_say · 19 | e.message:findi("chieftain") | [L20 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crystal/Historian_Baenek.lua#L20) \[Glight\] · Slagd, Frozentoe, 250, Glight, Snowchipper, courageous, dispatched, penetrate, caverns, defense |
| event\_say · 21 | e.message:findi("glight") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crystal/Historian_Baenek.lua#L22) \[ghost / last\] · Glight, Glight's, Brell, Fall, Peace, self-sacrifice, passageways, passageway, remaining, somewhere |
| event\_say · 23 | e.message:findi("ghost") | [L24 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crystal/Historian_Baenek.lua#L24) Glight's, None, sometimes, slightly, caverns, shivers, wailing · conflict |
| event\_say · 25 | e.message:findi("last") | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crystal/Historian_Baenek.lua#L26) \[creatures\] · Strange, Coldain, encountered, camouflage, throughout, abandoned, ancestors · standing, conflict |
| event\_say · 27 | e.message:findi("creature") | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crystal/Historian_Baenek.lua#L28) Gorr, stalagterrors, discovered, understand, tentacles, presence · hunt |
| event\_trade · 35 | Worn Coldain Tome #18237 | [L36 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crystal/Historian_Baenek.lua#L36) Book, Grudges, Brell, Burdael, stalagterrors', sometimes, evidence, fearsome, ghostly · directions, gratitude · variable • Faction Citizens of Froststone #460 10 • QuestReward none · XP 1000 · coin 0c 0s 0g 0p • spawn2 Ghost\_of\_Burdael · 121088, 0, 0, -308, -151, -554, 0 • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

