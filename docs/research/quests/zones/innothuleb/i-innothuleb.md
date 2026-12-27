# innothuleb · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[Dark Deathsinger](#i03223) · [Deblik Grumblok](#i03224) · [Forager Grik](#i03225) · [Kor Trainer Galdok](#i03226) · [Lynuga](#i03227)

## I03223

**Dark Deathsinger** · say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/innothuleb/Dark_Deathsinger.lua)

NPC candidates 413064

**Inputs** · hail / interested / mail / deliver to qeynos / deliver to freeport

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/innothuleb/Dark_Deathsinger.lua#L4) \[interested / mail\] · League, Antonican, Bards, delivering, interested, helping, mail · greeting, question · variable |
| event\_say · 5 | e.message:findi("interested") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/innothuleb/Dark_Deathsinger.lua#L6) \[deliver / Highpass / Freeport\] · Highpass, Freeport, messages, deliver, mail · request, directions, question |
| event\_say · 7 | e.message:findi("mail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/innothuleb/Dark_Deathsinger.lua#L8) \[interested\] · League, Antonican, Bards, adventurers, interested, travelers, messages, courier · trade, question |
| event\_say · 9 | e.message:findi("deliver to qeynos") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/innothuleb/Dark_Deathsinger.lua#L10) Tralyn, Marsinger, compensate, trouble, letter, guild, bard · request, directions • SummonItem Bardic Letter (Qeynos) #18154 |
| event\_say · 12 | e.message:findi("deliver to freeport") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/innothuleb/Dark_Deathsinger.lua#L13) Felisity, Starbright, Freeport, compensate, troubles, letter, guild, bard · request, directions • SummonItem Bardic Letter (Freeport) #18155 |

## I03224

**Deblik Grumblok** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/innothuleb/Deblik_Grumblok.lua)

Empty file. No dialogue inferred.

## I03225

**Forager Grik** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/innothuleb/Forager_Grik.lua)

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/innothuleb/Forager_Grik.lua#L4) Grikk, starving, forager, humble, people, leave · standing |
| event\_trade · 11 | Empty Vial #13375 | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/innothuleb/Forager_Grik.lua#L12) Grrrikk, Groak's, danger, liquid, return, quick, vial · request, warning • SummonItem Ochre Liquid #13376 • AddEXP 500 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03226

**Kor Trainer Galdok** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/innothuleb/Kor_Trainer_Galdok.lua)

Empty file. No dialogue inferred.

## I03227

**Lynuga** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/innothuleb/Lynuga.lua)

**Inputs** · hail / collecting / happy love bracers

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/innothuleb/Lynuga.lua#L8) \[collecting collecting\] · Hrrump, Lynuga, Leave, collecting · standing, question · variable • [L8 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/innothuleb/Lynuga.lua#L8) collecting |
| event\_say · 9 | e.message:findi("collecting") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/innothuleb/Lynuga.lua#L10) Gem's, collection, favorite, collect, thing's, really · request, question |
| event\_say · 11 | e.message:findi("happy love bracers") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/innothuleb/Lynuga.lua#L12) Happy, Dem, Neriak, Him, bracers, flame, green, tings, gave |
| event\_trade · 19 | Ruby #10035 | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/innothuleb/Lynuga.lua#L20) Mmm, Ruby, collection, valuable, someone, thing, dead · request, gratitude • Faction Broken Skull Clan #222 1 • Faction Shadowknights of Night Keep #308 -1 • Faction DaBashers #235 -1 • AddEXP 500 |
| event\_trade · 19>22 | Ruby #10035 → item\_random == 1 | SummonItem Ivandyr's Hoop #10082 · 6 |
| event\_trade · 19>24 | Ruby #10035 → item\_random \<= 10 | SummonItem Midnight Mallet #10081 · 5 |
| event\_trade · 19>26 | Ruby #10035 → otherwise | SummonItem Brutechopper #10080 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

