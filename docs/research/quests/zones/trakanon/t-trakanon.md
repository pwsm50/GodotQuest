# Trakanon's Teeth · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a human skeleton](#t05379) · [Crusader Vragor](#t05375) · [Emperor Ganak](#t05376) · [Kaiaren](#t05374) · [Kaiaren](#t05377) · [Zhaoku](#t05378)

## T05379

**a human skeleton** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/trakanon/a_human_skeleton.lua)

NPC candidates 95146

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("Hail") | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/trakanon/a_human_skeleton.lua#L4) Save, Soul, Wizard, Desp · directions |
| event\_trade · 11 | an Ornate Bottle #12962 | QuestReward bottle of swirling smoke #12965 · XP 0 · coin 0c 0s 0g 0p • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T05375

**Crusader Vragor** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/trakanon/Crusader_Vragor.lua)

NPC candidates 95106

**Inputs** · hail / rests / where

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/trakanon/Crusader_Vragor.lua#L4) \[rests\] · Grandmaster, Tynn, Sebilis, Iksar, created, rebirth, suppose, ending, caste · question |
| event\_say · 5 | e.message:findi("rests") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/trakanon/Crusader_Vragor.lua#L6) \[where\] · Master, Tynn, While, Trakanasaur, Zhaoku, interested, meditation, unyielding, swallowed, breathed · standing, question |
| event\_say · 7 | e.message:findi("where") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/trakanon/Crusader_Vragor.lua#L8) Without, Finish, stupendous, unfinished, crusader, questing, always · request |
| event\_trade · 14 | Stupendous Tome #18051 + Crusader's Coffin #17031 | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/trakanon/Crusader_Vragor.lua#L15) Zhaoku, Old, Sebilis, gigantic, finally, easily, missed, peace · directions • spawn2 Zhaoku · 95184, 0, 0, -1801, -2260, -365, 38 • Faction Swift Tails #444 10 • Faction Legion of Cabilis #441 5 • QuestReward none · XP 20000 · coin 0c 0s 0g 0p • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T05376

**Emperor Ganak** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/trakanon/Emperor_Ganak.lua)

NPC candidates 95034

**Inputs** · Hail / veeshan's peak / key to the chambers / medallions / task / glowing orb / Sebilis

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/trakanon/Emperor_Ganak.lua#L3) Ganak, Jaled, Dar, jaled-dar, slayer, aware, plane, since · greeting, question |
| event\_say · 4 | e.message:findi("veeshan's peak") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/trakanon/Emperor_Ganak.lua#L5) \[key to the chambers\] · Veeshans, Peak, Ring, Scale, existence, uninvited, chambers, presence, ancient · standing, conflict, question |
| event\_say · 6 | e.message:findi("key to the chambers") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/trakanon/Emperor_Ganak.lua#L7) \[medallions\] · Iksar, Kylong, Obulus, Jarsath, Kunzar, Finding, medallions, complete, fortress, warriors, yourself · request, standing, conflict |
| event\_say · 8 | e.message:findi("medallions") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/trakanon/Emperor_Ganak.lua#L9) Kunzar, Kylong, Nathsar, Obulus, Jarsath, Medallion, Trakanon, represented, different, people, return, tribes · request |
| event\_say · 10 | e.message:findi("task") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/trakanon/Emperor_Ganak.lua#L11) Veeshans, Peak, Ring, Scale, Trakanon, Trakanons, wurmslayers, individual, medallions, conquered, dedicated · request, hunt, standing, conflict |
| event\_say · 12 | e.message:findi("glowing orb") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/trakanon/Emperor_Ganak.lua#L13) \[medallions\] · Trakanon, Reaver, Sebilis, Iksar, representing, medallions, activated, likeness, crafted · request |
| event\_say · 14 | e.message:findi("Sebilis") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/trakanon/Emperor_Ganak.lua#L15) \[glowing orb\] · Sebilis, adventurer, tortured, glowing, jungles, wanders · question |
| event\_trade · 21 | Medallion of the Kunzar #19951 + Medallion of the Nathsar #19952 | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/trakanon/Emperor_Ganak.lua#L22) Sebilis, Trakanon, Scourge, Sibilisian, medallions, returned, resides, empire, people · request • QuestReward Trakanon Idol #20883 · XP 10000 · coin 0c 0s 0g 0p |
| event\_trade · 24 | Trakanon's Tooth #7276 + Medallion of the Obulus #19953 + Medallion of the Jarsath #19954 + Medallion of the Kylong #19955 | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/trakanon/Emperor_Ganak.lua#L25) Sebilisians, Soon, medallions, alongside, returning, prepared, ancient · directions, gratitude, conflict • QuestReward Key of Veeshan #20884 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T05374

**Kaiaren** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/trakanon/%23Kaiaren.lua)

NPC candidates 95105

**Inputs** · lheao / have a nice chat with them / how can i do this

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "1", 3600000 |
| event\_say · 7>8 | player:HasItem(1689) → e.message:findi("lheao") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/trakanon/%23Kaiaren.lua#L9) \[have a nice chat with them\] · Hmmm, Curse, Aradiel, Fists, master's, doesn't, suppose, writing, defeat · request, hunt, directions, gratitude, question |
| event\_say · 7>10 | player:HasItem(1689) → e.message:findi("have a nice chat with them") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/trakanon/%23Kaiaren.lua#L11) \[how you can do this\] · Fortunately, eventually, seamlessly, attention, certainly, ambition · directions, question |
| event\_say · 7>12 | player:HasItem(1689) → e.message:findi("how can i do this") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/trakanon/%23Kaiaren.lua#L13) Fists, Discipline, Fire, Fist, Eejag, egotistical, challenge, intensely, arrogant, another · directions |
| event\_trade · 21 | Celestial Fists #1683 | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/trakanon/%23Kaiaren.lua#L22) borrowed, library, reading, light, gave · directions, question • QuestReward Book of Celestial Fists #1689 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 24 | Charred Scale #1684 | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/trakanon/%23Kaiaren.lua#L25) Ahhh, Fists, Fist, Air, Earth, Water, Vorash, impressive, persevere, toppling, wherever, finally · request, hunt • QuestReward Charred Scale #1684 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 27 | Demon Fangs #1688 + Book of Celestial Fists #1689 | [L28 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/trakanon/%23Kaiaren.lua#L28) Vorash, Even, Remember, Xenevorash, nonetheless, individual, perfection, bloodshed, situation • QuestReward Celestial Fists #10652 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_timer · - | — | depop |

## T05377

**Kaiaren** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/trakanon/Kaiaren.lua)

NPC candidates 95105

**Inputs** · hail / celestial fists

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/trakanon/Kaiaren.lua#L4) Goooowwwaaayyy, gaaahh · standing |
| event\_say · 5 | e.message:findi("celestial fists") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/trakanon/Kaiaren.lua#L6) What's, Bah, Don't, They're, meheheheheeeeeeee, taaaaaagghhh, destroyed, fairy, waste · standing, question |
| event\_trade · - | — | [L12 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/trakanon/Kaiaren.lua#L12) Celestial, Fists, demon's, fangs, hands, wrong, book · request |
| event\_trade · 14 | Celestial Fists #1683 | [L15 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/trakanon/Kaiaren.lua#L15) wide-eyed, suddenly, attacks, looks • QuestReward Celestial Fists #1683 · XP 0 · coin 0c 0s 0g 0p • attack player.Name • unique\_spawn #Kaiaren · 95040, 0, 0, 2470, 306, -339, 0 |
| event\_trade · 19 | Charred Scale #1684 | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/trakanon/Kaiaren.lua#L20) Ahhh, Fists, Fist, Air, Earth, Water, Vorash, impressive, persevere, toppling, wherever, finally · request, hunt • QuestReward Charred Scale #1684 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 22 | Demon Fangs #1688 + Book of Celestial Fists #1689 | [L23 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/trakanon/Kaiaren.lua#L23) Vorash, Even, Remember, Xenevorash, nonetheless, individual, perfection, bloodshed, situation • QuestReward Celestial Fists #10652 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T05378

**Zhaoku** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/trakanon/Zhaoku.lua)

NPC candidates 95184

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 2700000 |
| event\_timer · - | — | depop |

