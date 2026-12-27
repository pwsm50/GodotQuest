# Lair of the Splitpaw · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[Brother Hayle](#i04468) · [player](#i04469)

## I04468

**Brother Hayle** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paw/Brother_Hayle.lua)

NPC candidates 18147

**Inputs** · hail / free \| help / rodcet / here \| cell / proof of nobility / xicotl

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paw/Brother_Hayle.lua#L6) Splitpaws, Rodcet, Nife, behind, fierce, cells, guide, light |
| event\_say · 7 | e.message:findi("free") or e.message:findi("help") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paw/Brother_Hayle.lua#L8) Rodcet, Nife, goodness, beacon, beasts, become, rescue |
| event\_say · 9 | e.message:findi("rodcet") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paw/Brother_Hayle.lua#L10) Rodcet, Nife, Prime, Healer, converted, creatures, martyrdom, executed, believe |
| event\_say · 11 | e.message:findi("here") or e.message:findi("cell") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paw/Brother_Hayle.lua#L12) Rodcet, Nife, converting, disciples, captured, believe, process · conflict |
| event\_say · 13>14 | e.message:findi("proof of nobility") → player:GetModCharacterFactionLevel(NPC.PrimaryFaction) \>= 750 | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paw/Brother_Hayle.lua#L15) \[Xicotl\] · Testimony, Truth, Sword, Faith, Soulfire, Hall, Xicotl, returned, finally, require, battle, earned · gratitude |
| event\_say · 13>16 | e.message:findi("proof of nobility") → player:GetModCharacterFactionLevel(NPC.PrimaryFaction) \>= 0 | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paw/Brother_Hayle.lua#L17) Temple, Life, entrusted, delicate, members, friend, matter |
| event\_say · 13>18 | e.message:findi("proof of nobility") → otherwise | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paw/Brother_Hayle.lua#L19) Until, Temple, Life, unwelcome, disgusts, presence, yourself, change |
| event\_say · 21>22 | e.message:findi("xicotl") → player:GetModCharacterFactionLevel(NPC.PrimaryFaction) \>= 0 | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paw/Brother_Hayle.lua#L23) Xicotl, Soulfire, Temple, Life, Mistmoore, Woe, Rodcet, Nife, shadowknight, frequently, attempted, attempt, invited |
| event\_say · 21>24 | e.message:findi("xicotl") → otherwise | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paw/Brother_Hayle.lua#L25) Until, Temple, Life, unwelcome, disgusts, presence, yourself, change |
| event\_trade · 36 | Temple Summons #18927 | [L37 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paw/Brother_Hayle.lua#L37) Temple, Life, Prime, Healer, Rodcet, Nife, Turn, Tyokan, Safe, strength, commune, journey, finish, needed · request, directions, gratitude, question • Faction Priests of Life #341 20 • Faction Knights of Thunder #280 6 • Faction Guards of Qeynos #262 10 • Faction Bloodsabers #221 5 • Faction Antonius Bayle #219 3 • QuestReward T.O.L. 2020 #13306 · exp 1000 |
| event\_trade · 45 | Sealed Note #18936 | [L46 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paw/Brother_Hayle.lua#L46) \[proof of nobility\] · Finally, Ariska, Soulfire, Per, Ariska's, Temple, Life, Hall, Truth, nobility, retrieve, degree, knight, orders · request • Faction Priests of Life #341 10 • Faction Knights of Thunder #280 3 • Faction Guards of Qeynos #262 5 • Faction Bloodsabers #221 -2 • Faction Antonius Bayle #219 1 • QuestReward Note #18937 · XP 200 · coin 0c 0s 0g 0p |
| event\_trade · 55 | player:GetModCharacterFactionLevel(NPC.PrimaryFaction) \>= 750 and Note #18937 + Brilliant Sword of Faith #13947 + Testimony #18828 + Glowing Sword Hilt #12197 |  |
| event\_trade · 55>56 | player:GetModCharacterFactionLevel(NPC.PrimaryFaction) \>= 750 and Note #18937 + Brilliant Sword of Faith #13947 + Testimony #18828 + Glowing Sword Hilt #12197 → player:GetModCharacterFactionLevel(NPC.PrimaryFaction) \>= 750 | [L57 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paw/Brother_Hayle.lua#L57) Soulfire, Rodcet, Nife, Marr, shadowknights, necromancers, yourself, trapped, called · standing • Faction Priests of Life #341 100 • Faction Knights of Thunder #280 30 • Faction Guards of Qeynos #262 50 • Faction Bloodsabers #221 -25 • Faction Antonius Bayle #219 15 • QuestReward SoulFire #5504 · exp 10000 |
| event\_trade · 55>64 | player:GetModCharacterFactionLevel(NPC.PrimaryFaction) \>= 750 and Note #18937 + Brilliant Sword of Faith #13947 + Testimony #18828 + Glowing Sword Hilt #12197 → otherwise | [L65 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paw/Brother_Hayle.lua#L65) Until, Temple, Life, unwelcome, disgusts, presence, yourself, change |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04469

**player** · shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paw/player.lua)

See the source for control flow or shared behavior.

