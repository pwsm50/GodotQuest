# Innothule Swamp · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a skeleton](#t01807) · [Basher Sklama](#t01808) · [Dark Deathsinger](#t01809) · [Forager Grik](#t01810) · [Lynuga](#t01811)

## T01807

**a skeleton** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/innothule/%23a_skeleton.lua)

NPC candidates 46154

**Inputs** · hail / captain

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/innothule/%23a_skeleton.lua#L3) Avast, Captain, Bones, Raise, anchor, island, matey, ship |
| event\_say · 4>5 | e.message:findi("captain") → player:GetFactionValue(NPC) \>= 200 | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/innothule/%23a_skeleton.lua#L6) Prexus, another, leavin', leaving, prexus', damned |
| event\_say · 4>7 | e.message:findi("captain") → player:GetFactionValue(NPC) \>= 0 | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/innothule/%23a_skeleton.lua#L8) You're, Darkones, stronger, yourself, masters, prove |
| event\_say · 4>9 | e.message:findi("captain") → otherwise | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/innothule/%23a_skeleton.lua#L10) Darkones, masters, assist, friend, rather, dead |
| event\_trade · 18 | player:GetFactionValue(NPC) \>= 200 and Ship in a Bottle #12218 | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/innothule/%23a_skeleton.lua#L19) \[where the minstrel\] · Aye, Let's, Basher, Avisk, minstrel, another, knowin', shoving, aboard · question • QuestReward The Captain #12215 · XP 25 · coin 0c 0s 0g 0p • depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01808

**Basher Sklama** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/innothule/Basher_Sklama.lua)

NPC candidates 46002

**Inputs** · hail / the captain

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/innothule/Basher_Sklama.lua#L3) weaklings, hunting, humans, elves, swamp |
| event\_say · 4 | e.message:findi("the captain") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/innothule/Basher_Sklama.lua#L5) Kaglari, skeleton, belong, island, little, speak • unique\_spawn #a\_skeleton · 52125, 0, 0, 216, -1757, -19.8, 131 |

## T01809

**Dark Deathsinger** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/innothule/Dark_Deathsinger.lua)

NPC candidates 46007

**Inputs** · hail / interested / mail \| deliver \| freeport / deliver \| Freeport

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/innothule/Dark_Deathsinger.lua#L5) \[interested / mail\] · League, Antonican, Bards, delivering, interested, helping, mail · greeting, question · variable |
| event\_say · 6 | e.message:findi("interested") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/innothule/Dark_Deathsinger.lua#L7) \[deliver / Freeport\] · Freeport, messages, deliver, needs, mail · request, directions, question |
| event\_say · 8 | e.message:findi("mail") and not e.message:findi("deliver") and not e.message:findi("freeport") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/innothule/Dark_Deathsinger.lua#L9) \[interested\] · League, Antonican, Bards, adventurers, interested, travelers, messages, courier · trade, question |
| event\_say · 10 | e.message:findi("deliver") or e.message:findi("Freeport") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/innothule/Dark_Deathsinger.lua#L11) Felisity, Starbright, Freeport, compensate, trouble, letter, guild, bard · request, directions • SummonCursorItem A Bardic Letter (Freeport) #18159 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01810

**Forager Grik** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/innothule/Forager_Grik.lua)

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/innothule/Forager_Grik.lua#L3) Grikk, starving, forager, humble, people, leave · standing |
| event\_trade · 10 | Empty Vial #13375 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/innothule/Forager_Grik.lua#L11) Grrrikk, Groak's, danger, liquid, return, quick, vial · request, warning • Faction Frogloks of Guk #251 1 • QuestReward Ochre Liquid #13376 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01811

**Lynuga** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/innothule/Lynuga.lua)

NPC candidates 46028

**Inputs** · hail / collecting

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/innothule/Lynuga.lua#L3) \[collecting\] · Hrrump, Lynuga, Leave, collecting · standing, question · variable |
| event\_say · 4 | e.message:findi("collecting") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/innothule/Lynuga.lua#L5) Gems, collection, favorite, collect, really, rubies · request, question |
| event\_trade · 13 | Ruby #10035 | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/innothule/Lynuga.lua#L14) Mmm, Ruby, collection, valuable, someone, thing, dead · request, gratitude • Faction Broken Skull Clan #222 5 • Faction Shadowknights of Night Keep #308 -5 • Faction Da Bashers #235 -5 • QuestReward Ivandyr's Hoop #10082 · XP 100 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_spawn · - | — | set\_timer "depop", 2700000 |
| event\_timer · 43 | e.timer == "depop" | depop\_with\_timer |

