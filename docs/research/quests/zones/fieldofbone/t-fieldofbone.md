# Field of Bone · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a lesser spirit](#t01002) · [an Iksar manslayer](#t01003) · [Crusader Quarg](#t00990) · [Gharg Oberbord](#t00991) · [Oracle Qulin](#t00992) · [Oracle Vauris](#t00993) · [Pendle Dashinger](#t00994) · [Trooper Chikzik](#t00995) · [Trooper Grouko](#t00996) · [Trooper Gummin](#t00997) · [Trooper Harpin](#t00998) · [Trooper Mozo](#t00999) · [Trooper Taer](#t01000) · [Warlord Zyzz](#t01001)

## T01002

**a lesser spirit** · say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/fieldofbone/a_lesser_spirit.lua)

NPC candidates 50306, 68251, 69149, 78211

**Inputs** · hail / yes / threatened my life / what are you \| who are you / know more

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 600000 |
| event\_say · 9>10 | player:GetFaction(NPC) \< 6 → e.message:findi("hail") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/fieldofbone/a_lesser_spirit.lua#L11) person's, shaman, life · request, question |
| event\_say · 9>12 | player:GetFaction(NPC) \< 6 → e.message:findi("yes") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/fieldofbone/a_lesser_spirit.lua#L13) person's, threaten, dislike, profit, death · conflict, question · variable |
| event\_say · 9>14 | player:GetFaction(NPC) \< 6 → e.message:findi("threatened my life") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/fieldofbone/a_lesser_spirit.lua#L15) nothingness, another, sadness, become, brings · gratitude, conflict |
| event\_say · 9>16 | player:GetFaction(NPC) \< 6 → e.message:findi("what are you") or e.message:findi("who are you") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/fieldofbone/a_lesser_spirit.lua#L17) important, shaman, isn't, wish · question |
| event\_say · 9>18 | player:GetFaction(NPC) \< 6 → e.message:findi("know more") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/fieldofbone/a_lesser_spirit.lua#L19) grandfather, wonderful, yourself, spirits, clouds · request, directions · variable • SummonCursorItem Tiny Gem #1665 |
| event\_say · 22 | randomize \> 50 | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/fieldofbone/a_lesser_spirit.lua#L23) Leave, blithering, decide, myself, tongue, wonder · directions, standing, conflict, question |
| event\_say · 24 | otherwise | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/fieldofbone/a_lesser_spirit.lua#L25) talking, refuse, novel, lump · standing |
| event\_timer · - | — | depop |

## T01003

**an Iksar manslayer** · trade, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/fieldofbone/an_Iksar_manslayer.lua)

NPC candidates 78066

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 a\_lesser\_spirit · 78211, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00990

**Crusader Quarg** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/fieldofbone/Crusader_Quarg.lua)

NPC candidates 78072

**Inputs** · hail / collect.\* rok nilok

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/fieldofbone/Crusader_Quarg.lua#L6) Crusaders, Greenmist, attention, seriously, salutes, feeble, stands |
| event\_say · 7>8 | e.message:findi("collect.\* rok nilok") → player:GetFactionValue(NPC) \>= 100 | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/fieldofbone/Crusader_Quarg.lua#L9) Inside, Mystic, Dovan, Rok, Nilok, crusaders, garrison, combine, deliver, inquire · request, directions • SummonCursorItem A Skull Chest #17035 |
| event\_say · 7>11 | e.message:findi("collect.\* rok nilok") → player:GetFactionValue(NPC) \>= 0 | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/fieldofbone/Crusader_Quarg.lua#L12) Show, Crusaders, Greenmist, devotion, greater, obtain, seek · directions |
| event\_say · 7>13 | e.message:findi("collect.\* rok nilok") → otherwise | [L14 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/fieldofbone/Crusader_Quarg.lua#L14) Temple, Terror, gnashes, members, avoid, eye's, glare |
| event\_trade · 22 | player:GetFactionValue(NPC) \>= 100 and The Bone Garrison #18054 | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/fieldofbone/Crusader_Quarg.lua#L23) Zand, Tower, Kurn, Skulls, Caste, Bone, Brethren, Field, fighting, perished, powerful, yourself, decades · request, directions • Faction Scaled Mystics #445 10 • Faction Legion of Cabilis #441 10 • QuestReward A Skull Chest #17034 · XP 10000 · coin 0c 0s 0g 0p |
| event\_trade · 28 | player:GetFactionValue(NPC) \>= 100 and Full C.O.B.B. Chest #12735 + Iron Cudgel of the Seer #5142 | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/fieldofbone/Crusader_Quarg.lua#L29) \[collect the Crusaders of Rok Nilok\] · Hierophants, Iron, Cudgel, Mystic, Crusaders, Rok, Nilok, instructed, collect, pleased, temple, done · request • Faction Scaled Mystics #445 10 • Faction Legion of Cabilis #441 10 • QuestReward Iron Cudgel of the Mystic #5143 · XP 20000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00991

**Gharg Oberbord** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/fieldofbone/Gharg_Oberbord.lua)

NPC candidates 78090

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "laugh", 3100000 |
| event\_timer · - | — | [L6 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/fieldofbone/Gharg_Oberbord.lua#L6) skeletons, heartily, laughs |

## T00992

**Oracle Qulin** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/fieldofbone/Oracle_Qulin.lua)

NPC candidates 78064

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 6 | A Dusty Iksar Skull #30984 | [L7 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/fieldofbone/Oracle_Qulin.lua#L7) Granix, ancient, brittle, cracked, fingers, recover · request • [L8 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/fieldofbone/Oracle_Qulin.lua#L8) completely, allowing, crystal, finally, parched • [L9 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/fieldofbone/Oracle_Qulin.lua#L9) Quietly, Sebilisian, Iksar, recognize, language, ancient, filling, oracles • [L10 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/fieldofbone/Oracle_Qulin.lua#L10) Even, completely, motioning, suddenly, leaving, stopped • [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/fieldofbone/Oracle_Qulin.lua#L11) Suddenly, Quilin's, submerged, attached, warning, corpse, entire · warning • spawn2 An\_Arisen\_Iksar · 78000, 0, 0, NPC.X + 5, NPC.Y, NPC.Z, NPC.Heading |
| event\_trade · 14 | Wet Skull Fragments #30985 | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/fieldofbone/Oracle_Qulin.lua#L15) Hierophant, Granix, particular, disposed, happened, properly, ancient · request • QuestReward Note to Granix #30986 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00993

**Oracle Vauris** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/fieldofbone/Oracle_Vauris.lua)

NPC candidates 78082

**Inputs** · hail / rile / xalgoz / other / venril / emperor

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3>4 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= 100 | [L5 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/fieldofbone/Oracle_Vauris.lua#L5) Oracle, Vauris, shifting, motions, silence, points, below |
| event\_say · 3>6 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= 0 | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/fieldofbone/Oracle_Vauris.lua#L7) dedication, discuss, matters, cause, prove |
| event\_say · 3>8 | e.message:findi("hail") → otherwise | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/fieldofbone/Oracle_Vauris.lua#L9) Slime, Leave, blithering, breath, common, decide, didn't · directions, standing, conflict, question · variable |
| event\_say · 11>12 | e.message:findi("rile") → player:GetFactionValue(NPC) \>= 100 | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/fieldofbone/Oracle_Vauris.lua#L13) \[emperor\] · Terror, Iksar, Rile's, Relics, Charasis, Rile, Ssrae, Vauris, unmentionable, traitorous, destroyed, necklace, powerful · question |
| event\_say · 11>14 | e.message:findi("rile") → player:GetFactionValue(NPC) \>= 0 | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/fieldofbone/Oracle_Vauris.lua#L15) dedication, discuss, matters, cause, prove |
| event\_say · 11>16 | e.message:findi("rile") → otherwise | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/fieldofbone/Oracle_Vauris.lua#L17) Slime, Leave, blithering, breath, common, decide, didn't · directions, standing, conflict, question · variable |
| event\_say · 19>20 | e.message:findi("xalgoz") → player:GetFactionValue(NPC) \>= 100 | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/fieldofbone/Oracle_Vauris.lua#L21) Rile's, Slaying, Rile, unfortunately, disruption, destroyed, disrupted, ancients · conflict · variable |
| event\_say · 19>22 | e.message:findi("xalgoz") → player:GetFactionValue(NPC) \>= 0 | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/fieldofbone/Oracle_Vauris.lua#L23) dedication, discuss, matters, cause, prove |
| event\_say · 19>24 | e.message:findi("xalgoz") → otherwise | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/fieldofbone/Oracle_Vauris.lua#L25) Slime, Leave, blithering, breath, common, decide, didn't · directions, standing, conflict, question · variable |
| event\_say · 27>28 | e.message:findi("other") → player:GetFactionValue(NPC) \>= 100 | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/fieldofbone/Oracle_Vauris.lua#L29) Serpents, Iksar, 3, incarnation, particular, emperor's, ancients, servants · request |
| event\_say · 27>30 | e.message:findi("other") → player:GetFactionValue(NPC) \>= 0 | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/fieldofbone/Oracle_Vauris.lua#L31) dedication, discuss, matters, cause, prove |
| event\_say · 27>32 | e.message:findi("other") → otherwise | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/fieldofbone/Oracle_Vauris.lua#L33) Slime, Leave, blithering, breath, common, decide, didn't · directions, standing, conflict, question · variable |
| event\_say · 35>36 | e.message:findi("venril") → player:GetFactionValue(NPC) \>= 100 | [L37 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/fieldofbone/Oracle_Vauris.lua#L37) Oracle's, Show, enlightenment, encountered, ancestors, emperor's, although · directions, question |
| event\_say · 35>38 | e.message:findi("venril") → player:GetFactionValue(NPC) \>= 0 | [L39 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/fieldofbone/Oracle_Vauris.lua#L39) dedication, discuss, matters, cause, prove |
| event\_say · 35>40 | e.message:findi("venril") → otherwise | [L41 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/fieldofbone/Oracle_Vauris.lua#L41) Slime, Leave, blithering, breath, common, decide, didn't · directions, standing, conflict, question · variable |
| event\_say · 43>44 | e.message:findi("emperor") → player:GetFactionValue(NPC) \>= 100 | [L45 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/fieldofbone/Oracle_Vauris.lua#L45) Seer, Were, understand, knowledge, ancients, follower, pathetic · directions |
| event\_say · 43>46 | e.message:findi("emperor") → player:GetFactionValue(NPC) \>= 0 | [L47 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/fieldofbone/Oracle_Vauris.lua#L47) dedication, discuss, matters, cause, prove |
| event\_say · 43>48 | e.message:findi("emperor") → otherwise | [L49 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/fieldofbone/Oracle_Vauris.lua#L49) Slime, Leave, blithering, breath, common, decide, didn't · directions, standing, conflict, question · variable |
| event\_trade · 58 | player:GetFactionValue(NPC) \>= 100 and Shrunken Iksar Skull Necklace #30989 | [L59 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/fieldofbone/Oracle_Vauris.lua#L59) Apparently, Vauris, Rile, immediately, intertwined, searching, allowing, necklace · conflict · variable • QuestReward Bag of Iksar Skull Dust #30990 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 62 | player:GetFactionValue(NPC) \>= 100 and A Changeling Essence #30991 + Bag of Iksar Skull Dust #30990 + Glowing Kunzar Amulet #30993 + Blackened Iksar bones #30992 | [L63 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/fieldofbone/Oracle_Vauris.lua#L63) Scaled, City, Kunzar, clairvoyance, birthplace, ancient, asunder, emperor · variable • QuestReward Iksar Relics #30994 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00994

**Pendle Dashinger** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/fieldofbone/Pendle_Dashinger.lua)

NPC candidates 78102

**Inputs** · hail / kaesora

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/fieldofbone/Pendle_Dashinger.lua#L3) \[Ruins of Kaesora\] · Ruins, Kaesora, visit · directions, greeting, question |
| event\_say · 4 | e.message:findi("kaesora") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/fieldofbone/Pendle_Dashinger.lua#L5) Kaesora, Among, Iksar, Empire, adventurer, libraries, yourself, ancient, temples |

## T00995

**Trooper Chikzik** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/fieldofbone/Trooper_Chikzik.lua)

NPC candidates 78073

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/fieldofbone/Trooper_Chikzik.lua#L3) Kaesora, Field, Bone, Death, Brood, Kotiz, Kaesora's, surrounding, legendary, sorcerers, location, grounds · conflict |

## T00996

**Trooper Grouko** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/fieldofbone/Trooper_Grouko.lua)

NPC candidates 78075

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/fieldofbone/Trooper_Grouko.lua#L3) Veer, Field, Bone, Within, Even, Kurn's, Tower, structures, treasures, grounds, nothing, raiders · conflict |

## T00997

**Trooper Gummin** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/fieldofbone/Trooper_Gummin.lua)

NPC candidates 78069

**Inputs** · hail / sign the restraining order

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/fieldofbone/Trooper_Gummin.lua#L3) Beware, thousand, warriors, grounds, beyond, fallen · warning |
| event\_say · 4 | e.message:findi("sign the restraining order") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/fieldofbone/Trooper_Gummin.lua#L5) Blast, Legion, Lager, Cabilis, bloodshed, condemned, sobriety, masters, bottle · request |
| event\_trade · - | — | [L11 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/fieldofbone/Trooper_Gummin.lua#L11) Legion, Lager, order · question |
| event\_trade · 13 | Legion Order #18242 + Legion Lager #12463 | [L14 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/fieldofbone/Trooper_Gummin.lua#L14) Love, Innoruuk, slowly, alone, along, enjoy, order • Faction Legion of Cabilis #441 1 • Faction Cabilis Residents #440 1 • Faction Scaled Mystics #445 1 • Faction Crusaders of Greenmist #442 1 • Faction Swift Tails #444 1 • QuestReward Legion Order #18243 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00998

**Trooper Harpin** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/fieldofbone/Trooper_Harpin.lua)

NPC candidates 78074

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/fieldofbone/Trooper_Harpin.lua#L3) Beware, Cabilis, inexperienced, dangerous, encounter, troopers, citizen · warning |

## T00999

**Trooper Mozo** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/fieldofbone/Trooper_Mozo.lua)

NPC candidates 78076

**Inputs** · hail / kill the decaying skeletons

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/fieldofbone/Trooper_Mozo.lua#L3) smugly • [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/fieldofbone/Trooper_Mozo.lua#L4) \[kill the decaying skeletons\] · Bah, Wetting, adventurer, skeletons, decaying, across, pant's · hunt, question |
| event\_say · 5 | e.message:findi("kill the decaying skeletons") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/fieldofbone/Trooper_Mozo.lua#L6) Ten, Velious, Hah, skeletons, collect, silvers, trouble, bounce · request, hunt, question |
| event\_trade · - | — | [L12 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/fieldofbone/Trooper_Mozo.lua#L12) chips, bone, four |
| event\_trade · 14 | Bone Chips #13073 + Bone Chips #13073 + Bone Chips #13073 + Bone Chips #13073 | [L15 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/fieldofbone/Trooper_Mozo.lua#L15) astonishment, gasp's • [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/fieldofbone/Trooper_Mozo.lua#L16) Wha, Fat, impersonating, achievement, froglok, piece's, thought · request, trade, question • Faction Legion of Cabilis #441 1 • Faction Cabilis Residents #440 1 • Faction Scaled Mystics #445 1 • Faction Crusaders of Greenmist #442 1 • Faction Swift Tails #444 1 • QuestReward none · XP 250 · coin 0c math.random(10)s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01000

**Trooper Taer** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/fieldofbone/Trooper_Taer.lua)

NPC candidates 78020

**Inputs** · hail / sign the restraining order

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/fieldofbone/Trooper_Taer.lua#L3) Cabilis, Field, Bone, suggest, within, close, place, walls · greeting |
| event\_say · 4 | e.message:findi("sign the restraining order") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/fieldofbone/Trooper_Taer.lua#L5) Hand, times, note, sign · request |
| event\_trade · 11 | Legion Order #18249 | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/fieldofbone/Trooper_Taer.lua#L12) Ozlot, Frogzin, Cabilis, Alas, Disbanded, brigade, forever, imagine, entire, lushes • Faction Legion of Cabilis #441 2 • Faction Cabilis Residents #440 1 • Faction Scaled Mystics #445 1 • Faction Crusaders of Greenmist #442 1 • Faction Swift Tails #444 1 • QuestReward Legion Order #18250 · XP 200 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01001

**Warlord Zyzz** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/fieldofbone/Warlord_Zyzz.lua)

NPC candidates 78077

**Inputs** · hail / tiny invaders

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/fieldofbone/Warlord_Zyzz.lua#L3) \[tiny invaders\] · Cabilis, exterminate, favorably, invaders, little, plenty |
| event\_say · 4 | e.message:findi("tiny invaders") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/fieldofbone/Warlord_Zyzz.lua#L5) Scorpion, Pincers, everywhere, scorpions, monsters, thinking, greater · request, trade |
| event\_trade · - | — | [L11 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/fieldofbone/Warlord_Zyzz.lua#L11) scorpion, awarded, pincers, bounty, return · request |
| event\_trade · 13>14 | player:GetFaction(NPC) \< 6 → Scorpion Pincer #12650 + Scorpion Pincer #12650 + Scorpion Pincer #12650 + Scorpion Pincer #12650 | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/fieldofbone/Warlord_Zyzz.lua#L15) Magnificent, scorpions, pincers, bounty, lesser • Faction Legion of Cabilis #441 3 • Faction Cabilis Residents #440 1 • Faction Scaled Mystics #445 1 • Faction Crusaders of Greenmist #442 1 • Faction Swift Tails #444 1 • QuestReward copper math.random(0,5) · silver math.random(0,5) · exp 2500 |
| event\_trade · 13>23 | player:GetFaction(NPC) \< 6 → Note to Iksar Lord #18213 | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/fieldofbone/Warlord_Zyzz.lua#L24) Apparently, Halt, Fill, difference, skeletons, continue, recruits, yourself · request, directions, question • QuestReward Charred Bone Box #17996 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 13>26 | player:GetFaction(NPC) \< 6 → Full Charred Bone Box #12668 | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/fieldofbone/Warlord_Zyzz.lua#L27) Farewell, weaponsmith, promised, geozite, survive, trooper · directions · variable • Faction Legion of Cabilis #441 5 • Faction Cabilis Residents #440 1 • Faction Scaled Mystics #445 1 • Faction Crusaders of Greenmist #442 1 • Faction Swift Tails #444 1 • QuestReward Geozite Tool #12657 · XP 1000 · coin 0c 0s 1g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

