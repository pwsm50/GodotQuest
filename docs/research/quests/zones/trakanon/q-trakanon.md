# Trakanon's Teeth · Quarm

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a human skeleton](#q05683) · [Crusader Vragor](#q05679) · [Emperor Ganak](#q05680) · [Kaiaren](#q05678) · [Kaiaren](#q05681) · [Zhaoku](#q05682)

## Q05683

**a human skeleton** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/trakanon/a_human_skeleton.lua)

NPC candidates 95146

**Inputs** · Hail

Source text matches [T05379](../../zones/trakanon/t-trakanon.md#t05379). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05679

**Crusader Vragor** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/trakanon/Crusader_Vragor.lua)

NPC candidates 95106

**Inputs** · hail / rests / where

Source text matches [T05375](../../zones/trakanon/t-trakanon.md#t05375). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05680

**Emperor Ganak** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/trakanon/Emperor_Ganak.lua)

NPC candidates 95034

**Inputs** · Hail / veeshan's peak / key to the chambers / medallions / task / glowing orb / Sebilis

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/trakanon/Emperor_Ganak.lua#L3) Ganak, Jaled, Dar, jaled-dar, slayer, aware, plane, since · greeting, question |
| event\_say · 4 | e.message:findi("veeshan's peak") | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/trakanon/Emperor_Ganak.lua#L5) \[key to the chambers\] · Veeshans, Peak, Ring, Scale, existence, uninvited, chambers, presence, ancient · standing, conflict, question |
| event\_say · 6 | e.message:findi("key to the chambers") | [L7 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/trakanon/Emperor_Ganak.lua#L7) \[medallions\] · Iksar, Kylong, Obulus, Jarsath, Kunzar, Finding, medallions, complete, fortress, warriors, yourself · request, standing, conflict |
| event\_say · 8 | e.message:findi("medallions") | [L9 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/trakanon/Emperor_Ganak.lua#L9) Kunzar, Kylong, Nathsar, Obulus, Jarsath, Medallion, Trakanon, represented, different, people, return, tribes · request |
| event\_say · 10 | e.message:findi("task") | [L11 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/trakanon/Emperor_Ganak.lua#L11) Veeshans, Peak, Ring, Scale, Trakanon, Trakanons, wurmslayers, individual, medallions, conquered, dedicated · request, hunt, standing, conflict |
| event\_say · 12 | e.message:findi("glowing orb") | [L13 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/trakanon/Emperor_Ganak.lua#L13) \[medallions\] · Trakanon, Reaver, Sebilis, Iksar, representing, medallions, activated, likeness, crafted · request |
| event\_say · 14 | e.message:findi("Sebilis") | [L15 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/trakanon/Emperor_Ganak.lua#L15) \[glowing orb\] · Sebilis, adventurer, tortured, glowing, jungles, wanders · question |
| event\_trade · 21 | Medallion of the Kunzar #19951 + Medallion of the Nathsar #19952 | [L22 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/trakanon/Emperor_Ganak.lua#L22) Sebilis, Trakanon, Scourge, Sibilisian, medallions, returned, resides, empire, people · request • QuestReward Trakanon Idol #20883 · XP 10000 · coin 0c 0s 0g 0p |
| event\_trade · 24 | Trakanon's Tooth #7276 + Medallion of the Obulus #19953 + Medallion of the Jarsath #19954 + Medallion of the Kylong #19955 | [L25 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/trakanon/Emperor_Ganak.lua#L25) Sebilisians, Soon, medallions, alongside, returning, prepared, ancient · directions, gratitude, conflict • QuestReward Key of Veeshan #20884 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q05678

**Kaiaren** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/trakanon/%23Kaiaren.lua)

NPC candidates 95105

**Inputs** · lheao / have a nice chat with them / how can i do this

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "1", 3600000 |
| event\_say · 7>8 | player:HasItem(1689) → e.message:findi("lheao") | [L9 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/trakanon/%23Kaiaren.lua#L9) \[have a nice chat with them\] · Hmmm, Curse, Aradiel, Fists, master's, doesn't, suppose, writing, defeat · request, hunt, directions, gratitude, question |
| event\_say · 7>10 | player:HasItem(1689) → e.message:findi("have a nice chat with them") | [L11 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/trakanon/%23Kaiaren.lua#L11) \[how you can do this\] · Fortunately, eventually, seamlessly, attention, certainly, ambition · directions, question |
| event\_say · 7>12 | player:HasItem(1689) → e.message:findi("how can i do this") | [L13 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/trakanon/%23Kaiaren.lua#L13) Fists, Discipline, Fire, Fist, Eejag, egotistical, challenge, intensely, arrogant, another · directions |
| event\_trade · 21 | Celestial Fists #1683 | [L22 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/trakanon/%23Kaiaren.lua#L22) borrowed, library, reading, light, gave · directions, question • QuestReward Book of Celestial Fists #1689 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 24 | Charred Scale #1684 | [L25 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/trakanon/%23Kaiaren.lua#L25) Ahhh, Fists, Fist, Air, Earth, Water, Vorash, impressive, persevere, toppling, wherever, finally · request, hunt • QuestReward Charred Scale #1684 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 27 | player.Level \>= 46 and Demon Fangs #1688 + Book of Celestial Fists #1689 | [L28 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/trakanon/%23Kaiaren.lua#L28) Vorash, Even, Remember, Xenevorash, nonetheless, individual, perfection, bloodshed, situation • QuestReward Celestial Fists #10652 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_timer · - | — | depop |

## Q05681

**Kaiaren** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/trakanon/Kaiaren.lua)

NPC candidates 95105

**Inputs** · hail / celestial fists

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/trakanon/Kaiaren.lua#L4) alone, leave, ahhh · standing |
| event\_say · 5 | e.message:findi("celestial fists") | [L6 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/trakanon/Kaiaren.lua#L6) What's, Bah, Don't, They're, meheheheheeeeeeee, taaaaaagghhh, destroyed, fairy, waste · standing, question |
| event\_trade · 13 | Celestial Fists #1683 | [L14 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/trakanon/Kaiaren.lua#L14) attacks, eyes, open, wide • QuestReward Celestial Fists #1683 · XP 0 · coin 0c 0s 0g 0p • attack player.Name • unique\_spawn #Kaiaren · 95040, 0, 0, 2470, 306, -339, 0 |
| event\_trade · 18 | Charred Scale #1684 | [L19 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/trakanon/Kaiaren.lua#L19) Ahhh, Fists, Fist, Air, Earth, Water, Vorash, impressive, persevere, toppling, wherever, finally · request, hunt • QuestReward Charred Scale #1684 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 21 | player.Level \>= 46 and Demon Fangs #1688 + Book of Celestial Fists #1689 | [L22 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/trakanon/Kaiaren.lua#L22) Vorash, Even, Remember, Xenevorash, nonetheless, individual, perfection, bloodshed, situation • QuestReward Celestial Fists #10652 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_death\_complete · - | — | [L29 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/trakanon/Kaiaren.lua#L29) trueform, discuss, further, lets · directions |

## Q05682

**Zhaoku** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/trakanon/Zhaoku.lua)

NPC candidates 95184

Source text matches [T05378](../../zones/trakanon/t-trakanon.md#t05378). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

