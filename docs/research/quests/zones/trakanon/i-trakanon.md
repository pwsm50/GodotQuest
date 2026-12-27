# Trakanon's Teeth · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a human skeleton](#i07412) · [Bloodeye](#i07379) · [Champion Arlek](#i07380) · [Champion Thenrin](#i07381) · [Commander Sils](#i07382) · [Crusader Vragor](#i07383) · [Crusader Zoglic](#i07384) · [Doom](#i07385) · [Dragontail](#i07386) · [Dreadlord Dekir](#i07387) · [Dreadlord Fanrik](#i07388) · [Ebon lotus](#i07389) · [Emperor Ganak](#i07390) · [Ffroaak](#i07391) · [Flayhte](#i07392) · [Hangman](#i07393) · [Harbinger Dronik](#i07394) · [Harbinger Josk](#i07395) · [Hierophant Ixyl](#i07396) · [Kaiaren](#i07378) · [Kaiaren](#i07397) · [Keeper Lasnik](#i07398) · [Keeper Sepsis](#i07399) · [Klok Denris](#i07400) · [Knight Dragol](#i07401) · [Master Fasliw](#i07402) · [Oracle Froskil](#i07403) · [Partisan Yinlen](#i07404) · [sabretooth tiger](#i07413) · [Sigra](#i07405) · [Silvermane](#i07406) · [Squire Glik](#i07407) · [Throkkok](#i07408) · [Thruke](#i07409) · [Titail Sinok](#i07410) · [Vessel Fryn](#i07411)

## I07412

**a human skeleton** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/trakanon/a_human_skeleton.lua)

NPC candidates 95058, 95125, 95146, 95138

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/trakanon/a_human_skeleton.lua#L7) Save, Soul, Wizard, Desp · directions |
| event\_trade · 13 | Ornate Bottle #12962 | SummonItem Bottle of Swirling Smoke #12965 • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07379

**Bloodeye** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/trakanon/Bloodeye.lua)

NPC candidates 95151

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 next\_mob\_id, 0, 0, next\_location.x, next\_location.y, next\_location.z, 0 |

## I07380

**Champion Arlek** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/trakanon/Champion_Arlek.lua)

NPC candidates 95176

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 next\_mob\_id, 0, 0, next\_location.x, next\_location.y, next\_location.z, 0 |

## I07381

**Champion Thenrin** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/trakanon/Champion_Thenrin.lua)

NPC candidates 95129

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 next\_mob\_id, 0, 0, next\_location.x, next\_location.y, next\_location.z, 0 |

## I07382

**Commander Sils** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/trakanon/Commander_Sils.lua)

NPC candidates 95130

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 next\_mob\_id, 0, 0, next\_location.x, next\_location.y, next\_location.z, 0 |

## I07383

**Crusader Vragor** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/trakanon/Crusader_Vragor.lua)

NPC candidates 95106

**Inputs** · hail / rests / where

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 9 | e.message:findi("hail") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/trakanon/Crusader_Vragor.lua#L10) \[rests\] · Grandmaster, Tynn, Sebilis, Iksar, created, rebirth, suppose, ending, caste · question |
| event\_say · 11 | e.message:findi("rests") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/trakanon/Crusader_Vragor.lua#L12) \[where\] · Master, Tynn, While, Trakanasaur, Zhaoku, interested, meditation, unyielding, swallowed, breathed · standing, question |
| event\_say · 13 | e.message:findi("where") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/trakanon/Crusader_Vragor.lua#L14) Without, Finish, stupendous, unfinished, crusader, questing, always · request |
| event\_trade · 20 | wf.started(e) and not player:HasItem(7968) and not player:HasItem(8226) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(95184) and Stupendous Tome #18051 + Crusader's Coffin #17031 | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/trakanon/Crusader_Vragor.lua#L23) Zhaoku, Old, Sebilis, gigantic, finally, easily, missed, peace · directions • [L24 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/trakanon/Crusader_Vragor.lua#L24) Crusader, Vragor, vanishes, behind, relief, thing, left • unique\_spawn Zhaoku · 95184, 0, 0, -1801, -2260, -365, 76 • AddEXP 20000 • Faction Swift Tails #444 20 • Faction Legion of Cabilis #441 10 • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07384

**Crusader Zoglic** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/trakanon/Crusader_Zoglic.lua)

NPC candidates 95161

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 next\_mob\_id, 0, 0, next\_location.x, next\_location.y, next\_location.z, 0 |

## I07385

**Doom** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/trakanon/Doom.lua)

NPC candidates 95175

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 next\_mob\_id, 0, 0, next\_location.x, next\_location.y, next\_location.z, 0 |

## I07386

**Dragontail** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/trakanon/Dragontail.lua)

NPC candidates 95157

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 next\_mob\_id, 0, 0, next\_location.x, next\_location.y, next\_location.z, 0 |

## I07387

**Dreadlord Dekir** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/trakanon/Dreadlord_Dekir.lua)

NPC candidates 95166

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 next\_mob\_id, 0, 0, next\_location.x, next\_location.y, next\_location.z, 0 |

## I07388

**Dreadlord Fanrik** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/trakanon/Dreadlord_Fanrik.lua)

NPC candidates 95153

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 next\_mob\_id, 0, 0, next\_location.x, next\_location.y, next\_location.z, 0 |

## I07389

**Ebon lotus** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/trakanon/Ebon_lotus.lua)

NPC candidates 95164

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 next\_mob\_id, 0, 0, next\_location.x, next\_location.y, next\_location.z, 0 |

## I07390

**Emperor Ganak** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/trakanon/Emperor_Ganak.lua)

NPC candidates 95034

**Inputs** · hail / veeshan's peak / key to the chambers / medallions / task / glowing orb / Sebilis

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/trakanon/Emperor_Ganak.lua#L7) Ganak, Jaled, Dar, jaled-dar, slayer, aware, plane, since · greeting, question |
| event\_say · 8 | e.message:findi("veeshan's peak") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/trakanon/Emperor_Ganak.lua#L9) \[key to the chambers\] · Veeshans, Peak, Ring, Scale, existence, uninvited, chambers, presence, ancient · standing, conflict, question |
| event\_say · 10 | e.message:findi("key to the chambers") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/trakanon/Emperor_Ganak.lua#L11) \[medallions\] · Iksar, Kylong, Obulus, Jarsath, Kunzar, Finding, medallions, complete, fortress, warriors, yourself · request, standing, conflict |
| event\_say · 12 | e.message:findi("medallions") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/trakanon/Emperor_Ganak.lua#L13) Kunzar, Kylong, Nathsar, Obulus, Jarsath, Medallion, Trakanon, represented, different, people, return, tribes · request |
| event\_say · 14 | e.message:findi("task") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/trakanon/Emperor_Ganak.lua#L15) Veeshans, Peak, Ring, Scale, Trakanon, Trakanons, wurmslayers, individual, medallions, conquered, dedicated · request, hunt, standing, conflict |
| event\_say · 16 | e.message:findi("glowing orb") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/trakanon/Emperor_Ganak.lua#L17) \[medallions\] · Trakanon, Reaver, Sebilis, Iksar, representing, medallions, activated, likeness, crafted · request |
| event\_say · 18 | e.message:findi("Sebilis") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/trakanon/Emperor_Ganak.lua#L19) \[glowing orb\] · Sebilis, adventurer, tortured, glowing, jungles, wanders · question |
| event\_trade · 25 | Medallion of the Kunzar #19951 + Medallion of the Nathsar #19952 | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/trakanon/Emperor_Ganak.lua#L26) Sebilis, Trakanon, Scourge, Sibilisian, medallions, returned, resides, empire, people · request • SummonItem Trakanon Idol #20883 • AddEXP 10000 • set\_zone\_flag 89 |
| event\_trade · 30 | Trakanon's Tooth #7276 + Medallion of the Obulus #19953 + Medallion of the Jarsath #19954 + Medallion of the Kylong #19955 | [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/trakanon/Emperor_Ganak.lua#L31) Sebilisians, Soon, medallions, alongside, returning, prepared, ancient · directions, gratitude, conflict • SummonItem Key of Veeshan #20884 • set\_zone\_flag 108 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07391

**Ffroaak** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/trakanon/Ffroaak.lua)

NPC candidates 95165

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 next\_mob\_id, 0, 0, next\_location.x, next\_location.y, next\_location.z, 0 |

## I07392

**Flayhte** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/trakanon/Flayhte.lua)

NPC candidates 95172

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 next\_mob\_id, 0, 0, next\_location.x, next\_location.y, next\_location.z, 0 |

## I07393

**Hangman** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/trakanon/Hangman.lua)

NPC candidates 95154

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 next\_mob\_id, 0, 0, next\_location.x, next\_location.y, next\_location.z, 0 |

## I07394

**Harbinger Dronik** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/trakanon/Harbinger_Dronik.lua)

NPC candidates 95162

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 next\_mob\_id, 0, 0, next\_location.x, next\_location.y, next\_location.z, 0 |

## I07395

**Harbinger Josk** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/trakanon/Harbinger_Josk.lua)

NPC candidates 95150

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 next\_mob\_id, 0, 0, next\_location.x, next\_location.y, next\_location.z, 0 |

## I07396

**Hierophant Ixyl** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/trakanon/Hierophant_Ixyl.lua)

NPC candidates 95178

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 next\_mob\_id, 0, 0, next\_location.x, next\_location.y, next\_location.z, 0 |

## I07378

**Kaiaren** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/trakanon/%2523Kaiaren.lua)

NPC candidates 95105

**Inputs** · lheao / have a nice chat with them / how can i do this \| how you can do this

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 1800000 |
| event\_say · 13>14 | player:HasItem(1689) → e.message:findi("lheao") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/trakanon/%2523Kaiaren.lua#L15) \[have a nice chat with them\] · Hmmm, Curse, Aradiel, Fists, master's, doesn't, suppose, writing, defeat · request, hunt, directions, gratitude, question |
| event\_say · 13>16 | player:HasItem(1689) → e.message:findi("have a nice chat with them") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/trakanon/%2523Kaiaren.lua#L17) \[how you can do this\] · Fortunately, eventually, seamlessly, attention, certainly, ambition · directions, question |
| event\_say · 13>18 | player:HasItem(1689) → e.message:findi("how can i do this") or e.message:findi("how you can do this") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/trakanon/%2523Kaiaren.lua#L19) Fists, Discipline, Fire, Fist, Eejag, egotistical, challenge, intensely, arrogant, another · directions |
| event\_trade · 26 | player:Class() == "Monk" and Celestial Fists #1683 | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/trakanon/%2523Kaiaren.lua#L27) borrowed, library, reading, light, gave · directions, question • SummonItem Book of Celestial Fists #1689 |
| event\_trade · 29 | player:Class() == "Monk" and Charred Scale #1684 | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/trakanon/%2523Kaiaren.lua#L30) Ahhh, Fist, Air, impressive, wherever, indeed, scale, luck · request • SummonItem Charred Scale #1684 |
| event\_trade · 32 | player:Class() == "Monk" and Demon Fangs #1688 + Book of Celestial Fists #1689 | [L33 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/trakanon/%2523Kaiaren.lua#L33) breathes, relieved, weight, looks, bows • [L34 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/trakanon/%2523Kaiaren.lua#L34) Vorash, Even, Remember, Xenevorash, nonetheless, individual, perfection, bloodshed, situation • SummonItem Celestial Fists #10652 • set\_global "MnkEpic1", "1", 5, "Y1" |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_timer · 42 | e.timer == "depop" | depop |

## I07397

**Kaiaren** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/trakanon/Kaiaren.lua)

NPC candidates 95105

**Inputs** · hail / celestial fists

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 9 | e.message:findi("hail") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/trakanon/Kaiaren.lua#L10) alone, leave, ahhh · standing |
| event\_say · 11 | e.message:findi("celestial fists") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/trakanon/Kaiaren.lua#L12) What's, Bah, Don't, They're, meheheheheeeeeeee, taaaaaagghhh, destroyed, fairy, waste · standing, question |
| event\_trade · 18 | player:Class() == "Monk" and Celestial Fists #1683 | [L19 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/trakanon/Kaiaren.lua#L19) attacks, eyes, open, wide • SummonItem Celestial Fists #1683 • attack player.Name • spawn2 #Kaiaren · 95183, 0, 0, 2470, 306, -339, 0 |
| event\_trade · 23 | player:Class() == "Monk" and Charred Scale #1684 | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/trakanon/Kaiaren.lua#L24) Ahhh, Fist, Air, impressive, wherever, indeed, scale, luck · request • SummonItem Charred Scale #1684 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_death\_complete · - | — | [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/trakanon/Kaiaren.lua#L31) trueform, discuss, further, lets · directions |

## I07398

**Keeper Lasnik** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/trakanon/Keeper_Lasnik.lua)

NPC candidates 95167

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 next\_mob\_id, 0, 0, next\_location.x, next\_location.y, next\_location.z, 0 |

## I07399

**Keeper Sepsis** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/trakanon/Keeper_Sepsis.lua)

NPC candidates 95158

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 next\_mob\_id, 0, 0, next\_location.x, next\_location.y, next\_location.z, 0 |

## I07400

**Klok Denris** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/trakanon/Klok_Denris.lua)

NPC candidates 95160

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 next\_mob\_id, 0, 0, next\_location.x, next\_location.y, next\_location.z, 0 |

## I07401

**Knight Dragol** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/trakanon/Knight_Dragol.lua)

NPC candidates 95155

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 next\_mob\_id, 0, 0, next\_location.x, next\_location.y, next\_location.z, 0 |

## I07402

**Master Fasliw** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/trakanon/Master_Fasliw.lua)

NPC candidates 95179

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 next\_mob\_id, 0, 0, next\_location.x, next\_location.y, next\_location.z, 0 |

## I07403

**Oracle Froskil** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/trakanon/Oracle_Froskil.lua)

NPC candidates 95107

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 next\_mob\_id, 0, 0, next\_location.x, next\_location.y, next\_location.z, 0 |

## I07404

**Partisan Yinlen** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/trakanon/Partisan_Yinlen.lua)

NPC candidates 95170

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 next\_mob\_id, 0, 0, next\_location.x, next\_location.y, next\_location.z, 0 |

## I07413

**sabretooth tiger** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/trakanon/sabretooth_tiger.lua)

NPC candidates 95069, 95086, 95097

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_killed\_merit · 4>5>8 | player:IsTaskActive(5789) → math.random(100) \<= 30 → otherwise | [L9 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/trakanon/sabretooth_tiger.lua#L9) impression, pattern, perfect, search, bags · directions |

## I07405

**Sigra** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/trakanon/Sigra.lua)

NPC candidates 95182

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 next\_mob\_id, 0, 0, next\_location.x, next\_location.y, next\_location.z, 0 |

## I07406

**Silvermane** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/trakanon/Silvermane.lua)

NPC candidates 95169

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 next\_mob\_id, 0, 0, next\_location.x, next\_location.y, next\_location.z, 0 |

## I07407

**Squire Glik** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/trakanon/Squire_Glik.lua)

NPC candidates 95159

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 next\_mob\_id, 0, 0, next\_location.x, next\_location.y, next\_location.z, 0 |

## I07408

**Throkkok** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/trakanon/Throkkok.lua)

NPC candidates 95177

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 next\_mob\_id, 0, 0, next\_location.x, next\_location.y, next\_location.z, 0 |

## I07409

**Thruke** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/trakanon/Thruke.lua)

NPC candidates 95171

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 next\_mob\_id, 0, 0, next\_location.x, next\_location.y, next\_location.z, 0 |

## I07410

**Titail Sinok** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/trakanon/Titail_Sinok.lua)

NPC candidates 95149

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 next\_mob\_id, 0, 0, next\_location.x, next\_location.y, next\_location.z, 0 |

## I07411

**Vessel Fryn** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/trakanon/Vessel_Fryn.lua)

NPC candidates 95156

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 next\_mob\_id, 0, 0, next\_location.x, next\_location.y, next\_location.z, 0 |

