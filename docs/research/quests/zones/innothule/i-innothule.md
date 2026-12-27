# Innothule Swamp · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a skeleton](#i03221) · [Basher Sklama](#i03215) · [Dark Deathsinger](#i03216) · [Deblik Grumblok](#i03217) · [Forager Grik](#i03218) · [Kor Trainer Galdok](#i03219) · [Lynuga](#i03220) · [player](#i03222) · [Sugal the Fist](#i03214)

## I03221

**a skeleton** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/innothule/a_skeleton.lua)

NPC candidates 52056, 51148, 52118, 52119, 46108

**Inputs** · Hail / come back to the closet

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("Hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/innothule/a_skeleton.lua#L8) Avast, Captain, Bones, Raise, anchor, island, matey, ship |
| event\_say · 9>10 | e.message:findi("come back to the closet") → pfaction \> 5 | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/innothule/a_skeleton.lua#L11) Darkones, masters, assist, friend, rather, dead |
| event\_say · 9>12 | e.message:findi("come back to the closet") → pfaction \> 4 | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/innothule/a_skeleton.lua#L13) You're, Darkones, stronger, yourself, masters, prove |
| event\_say · 9>14 | e.message:findi("come back to the closet") → otherwise | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/innothule/a_skeleton.lua#L15) Prexus, another, leavin', leaving, prexus', damned |
| event\_trade · 23 | Ship in a Bottle #12218 | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/innothule/a_skeleton.lua#L24) \[where the minstrel\] · Aye, Let's, Basher, Avisk, minstrel, another, knowin', shoving, aboard · question • SummonItem The Captain #12215 • depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03215

**Basher Sklama** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/innothule/Basher_Sklama.lua)

NPC candidates 46002

**Inputs** · hail / where the captain \| seen the captain

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/innothule/Basher_Sklama.lua#L3) weaklings, hunting, humans, elves, swamp |
| event\_say · 4 | e.message:findi("where the captain") or e.message:findi("seen the captain") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/innothule/Basher_Sklama.lua#L5) Kaglari, skeleton, belong, island, little, speak • unique\_spawn a\_skeleton · 46108, 0, 0, -6.7, -1422, -12.25, 0 |

## I03216

**Dark Deathsinger** · say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/innothule/Dark_Deathsinger.lua)

NPC candidates 46007

**Inputs** · hail / interested \| deliver \| qeynos \| freeport / mail \| deliver \| interested \| qeynos \| freeport / qeynos / freeport

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/innothule/Dark_Deathsinger.lua#L4) \[interested / mail\] · League, Antonican, Bards, delivering, interested, helping, mail · greeting, question · variable |
| event\_say · 5 | e.message:findi("interested") or (e.message:findi("deliver") and not e.message:findi("qeynos") and not e.message:findi("freeport")) | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/innothule/Dark_Deathsinger.lua#L6) \[deliver / Qeynos / Freeport\] · Qeynos, Freeport, messages, deliver, mail · request, directions, question |
| event\_say · 7 | e.message:findi("mail") and not e.message:findi("deliver") and not e.message:findi("interested") and not e.message:findi("qeynos") and not e.message:findi("freeport") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/innothule/Dark_Deathsinger.lua#L8) \[interested\] · League, Antonican, Bards, adventurers, interested, travelers, messages, courier · trade, question |
| event\_say · 9 | e.message:findi("qeynos") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/innothule/Dark_Deathsinger.lua#L10) Tralyn, Marsinger, compensate, trouble, letter, guild, bard · request, directions • SummonItem Bardic Letter (Qeynos) #18154 |
| event\_say · 12 | e.message:findi("freeport") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/innothule/Dark_Deathsinger.lua#L13) Felisity, Starbright, Freeport, compensate, troubles, letter, guild, bard · request, directions • SummonItem Bardic Letter (Freeport) #18155 |

## I03217

**Deblik Grumblok** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/innothule/Deblik_Grumblok.lua)

Empty file. No dialogue inferred.

## I03218

**Forager Grik** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/innothule/Forager_Grik.lua)

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/innothule/Forager_Grik.lua#L4) Grikk, starving, forager, humble, people, leave · standing |
| event\_trade · 11 | Empty Vial #13375 | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/innothule/Forager_Grik.lua#L12) Grrrikk, Groak's, danger, liquid, return, quick, vial · request, warning • SummonItem Ochre Liquid #13376 • AddEXP 500 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03219

**Kor Trainer Galdok** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/innothule/Kor_Trainer_Galdok.lua)

Empty file. No dialogue inferred.

## I03220

**Lynuga** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/innothule/Lynuga.lua)

NPC candidates 46028

**Inputs** · hail / collecting / happy love bracers

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/innothule/Lynuga.lua#L8) \[collecting\] · Hrrump, Lynuga, Leave, collecting · standing, question · variable |
| event\_say · 9 | e.message:findi("collecting") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/innothule/Lynuga.lua#L10) Gem's, collection, favorite, collect, thing's, really · request, question |
| event\_say · 11 | e.message:findi("happy love bracers") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/innothule/Lynuga.lua#L12) Happy, Dem, Neriak, Him, bracers, flame, green, tings, gave |
| event\_trade · 19 | Ruby #10035 | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/innothule/Lynuga.lua#L20) Mmm, Ruby, collection, valuable, someone, thing, dead · request, gratitude • Faction Broken Skull Clan #222 1 • Faction Shadowknights of Night Keep #308 -1 • Faction DaBashers #235 -1 • AddEXP 500 |
| event\_trade · 19>22 | Ruby #10035 → item\_random == 1 | SummonItem Ivandyr's Hoop #10082 |
| event\_trade · 19>24 | Ruby #10035 → item\_random \<= 10 | SummonItem Midnight Mallet #10081 |
| event\_trade · 19>26 | Ruby #10035 → otherwise | SummonItem Brutechopper #10080 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03222

**player** · shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/innothule/player.lua)

See the source for control flow or shared behavior.

## I03214

**Sugal the Fist** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/innothule/%2523Sugal_the_Fist.lua)

Empty file. No dialogue inferred.

