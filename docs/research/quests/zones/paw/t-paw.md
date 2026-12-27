# Lair of the Splitpaw · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[Brother Hayle](#t02823) · [Ghanex Drah](#t02824) · [Kurrpok Splitpaw](#t02822) · [player](#t02826) · [Zixx Nenix](#t02825)

## T02823

**Brother Hayle** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paw/Brother_Hayle.lua)

NPC candidates 18071

**Inputs** · hail / free \| help / rodcet / here \| cell / proof of nobility / xicotl

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paw/Brother_Hayle.lua#L3) Splitpaws, Rodcet, Nife, behind, fierce, cells, guide, light |
| event\_say · 4 | e.message:findi("free") or e.message:findi("help") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paw/Brother_Hayle.lua#L5) Rodcet, Nife, goodness, beacon, beasts, become, rescue |
| event\_say · 6 | e.message:findi("rodcet") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paw/Brother_Hayle.lua#L7) Rodcet, Nife, Prime, Healer, converted, creatures, martyrdom, executed, believe |
| event\_say · 8 | e.message:findi("here") or e.message:findi("cell") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paw/Brother_Hayle.lua#L9) Rodcet, Nife, converting, disciples, captured, believe, process · conflict |
| event\_say · 10>11 | e.message:findi("proof of nobility") → player:GetFactionValue(NPC) \>= 750 | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paw/Brother_Hayle.lua#L12) \[Xicotl\] · Testimony, Truth, Sword, Faith, Soulfire, Hall, Xicotl, returned, finally, require, battle, earned · gratitude |
| event\_say · 10>13 | e.message:findi("proof of nobility") → player:GetFactionValue(NPC) \>= 0 | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paw/Brother_Hayle.lua#L14) Temple, Life, entrusted, delicate, members, friend, matter |
| event\_say · 10>15 | e.message:findi("proof of nobility") → otherwise | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paw/Brother_Hayle.lua#L16) Until, Temple, Life, unwelcome, disgusts, presence, yourself, change |
| event\_say · 18>19 | e.message:findi("xicotl") → player:GetFactionValue(NPC) \>= 0 | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paw/Brother_Hayle.lua#L20) Xicotl, Soulfire, Temple, Life, Mistmoore, Woe, Rodcet, Nife, shadowknight, frequently, attempted, attempt, invited |
| event\_say · 18>21 | e.message:findi("xicotl") → otherwise | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paw/Brother_Hayle.lua#L22) Until, Temple, Life, unwelcome, disgusts, presence, yourself, change |
| event\_trade · - | — | [L29 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paw/Brother_Hayle.lua#L29) \[proof of nobility\] · Soulfire, Testimony, Truth, Sword, Faith, nobility, returned, require, proof, hand · request |
| event\_trade · 31 | Temple Summons #18927 | [L32 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paw/Brother_Hayle.lua#L32) Temple, Life, Prime, Healer, Rodcet, Nife, Turn, Tyokan, Safe, strength, commune, journey, finish, needed · request, directions, gratitude, question • Faction Priests of Life #341 20 • Faction Knights of Thunder #280 6 • Faction Guards of Qeynos #262 10 • Faction Bloodsabers #221 -5 • Faction Antonius Bayle #219 3 • QuestReward T.O.L. 2020 #13306 · exp 1000 |
| event\_trade · 40 | A Sealed Note #18936 | [L41 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paw/Brother_Hayle.lua#L41) \[proof of nobility\] · Finally, Ariska, Soulfire, Per, Ariska's, Temple, Life, Hall, Truth, nobility, retrieve, degree, knight, orders · request • Faction Priests of Life #341 10 • Faction Knights of Thunder #280 3 • Faction Guards of Qeynos #262 5 • Faction Bloodsabers #221 -2 • Faction Antonius Bayle #219 1 • QuestReward A Note #18937 · XP 200 · coin 0c 0s 0g 0p |
| event\_trade · 48 | A Note #18937 + Brilliant Sword of Faith #13947 + Testimony #18828 + Glowing Sword Hilt #12197 |  |
| event\_trade · 48>49 | A Note #18937 + Brilliant Sword of Faith #13947 + Testimony #18828 + Glowing Sword Hilt #12197 → player:GetFactionValue(NPC) \>= 750 | [L50 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paw/Brother_Hayle.lua#L50) Soulfire, Rodcet, Nife, Marr, shadowknights, necromancers, yourself, trapped, called · standing • Faction Priests of Life #341 100 • Faction Knights of Thunder #280 30 • Faction Guards of Qeynos #262 50 • Faction Bloodsabers #221 -25 • Faction Antonius Bayle #219 15 • QuestReward SoulFire #5504 · exp 10000 |
| event\_trade · 48>57 | A Note #18937 + Brilliant Sword of Faith #13947 + Testimony #18828 + Glowing Sword Hilt #12197 → otherwise | [L58 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paw/Brother_Hayle.lua#L58) Until, Temple, Life, unwelcome, disgusts, presence, yourself, change • DeleteQuestLoot |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02824

**Ghanex Drah** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paw/Ghanex_Drah.lua)

NPC candidates 18006

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | unique\_spawn Ghanex\_the\_Resurrected · 18032, 0, 0, -172, 1263, 2.7, 0 |

## T02822

**Kurrpok Splitpaw** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paw/%23Kurrpok_Splitpaw.lua)

NPC candidates 18027

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | unique\_spawn Zixx\_Nenix · 18026, 15, 0, -189, 623, 4.95, 195 |

## T02826

**player** · shared · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paw/player.lua)

See the source for control flow or shared behavior.

## T02825

**Zixx Nenix** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paw/Zixx_Nenix.lua)

NPC candidates 18026

**Inputs** · hail / what.\* eye

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paw/Zixx_Nenix.lua#L3) \[eye\] · live, turn |
| event\_say · 4 | e.message:findi("what.\* eye") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paw/Zixx_Nenix.lua#L5) Don't, myself, guess, dumb, i'll, play • attack player.Name |
| event\_trade · 13 | Ruby Pendant #13985 | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/paw/Zixx_Nenix.lua#L14) Ring, servitude, unnoticed, conquer, lands • Faction Ring of Scale #304 20 • Faction League of Antonican Bards #284 -10 • Faction Mayong Mistmoore #285 -5 • Faction Trakanon #315 -2 • Faction Carson McCabe #329 -2 • QuestReward none · XP 25000 · coin math.random(10)c math.random(10)s math.random(10)g math.random(5)p • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

