# v0 · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a black reaver](#i07641) · [a black reaver](#i07642) · [a black reaver](#i07643) · [a black reaver](#i07644) · [a fire sprite](#i07649) · [a goblin traitor](#i07650) · [an angry goblin](#i07651) · [an enslaved iksar](#i07652) · [an Iksar slave](#i07639) · [an Iksar slave](#i07640) · [Brother Hayle](#i07645) · [Eejag](#i07646) · [goblin runner](#i07653) · [goblin scout](#i07654) · [Tizina](#i07647) · [Warlord Skargus](#i07648)

## I07641

**a black reaver** · trade, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v0/90000.lua)

NPC candidates 90000

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 4 | chance\_spawn \<= 80 | spawn2 a\_black\_reaver · 90000, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_death\_complete · 6 | otherwise | unique\_spawn #Neh\`Ashiir · 90184, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07642

**a black reaver** · trade, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v0/90010.lua)

NPC candidates 90010

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 4 | chance\_spawn \<= 80 | spawn2 a\_black\_reaver · 90010, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_death\_complete · 6 | otherwise | unique\_spawn #Lord\_Rak\`Ashiir · 90174, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07643

**a black reaver** · trade, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v0/90012.lua)

NPC candidates 90012

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 4 | chance\_spawn \<= 80 | spawn2 a\_black\_reaver · 90012, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_death\_complete · 6 | otherwise | unique\_spawn Lord\_Ghiosk · 90180, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07644

**a black reaver** · trade, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v0/90199.lua)

NPC candidates 90199

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 4 | chance\_spawn \<= 80 | spawn2 a\_black\_reaver · 90199, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_death\_complete · 6 | otherwise | spawn2 eq.ChooseRandom(90210,90211,90201,90203,90218,90219), 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07649

**a fire sprite** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v0/a_fire_sprite.lua)

**Inputs** · hail / challenge eejag

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v0/a_fire_sprite.lua#L3) ignores |
| event\_say · 4 | e.message:findi("challenge eejag") | unique\_spawn Eejag · 27119, 0, 0, 298, 1037, -60, 0 |

## I07650

**a goblin traitor** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v0/a_goblin_traitor.lua)

**Inputs** · hail / plan / evidence

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6>7 | player:GetFaction(NPC) \< 3 → e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v0/a_goblin_traitor.lua#L8) Serve, Sarnak, Humm, believe, token, ring, send, show · question |
| event\_say · 6>9 | player:GetFaction(NPC) \< 3 → e.message:findi("plan") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v0/a_goblin_traitor.lua#L10) \[evidence\] · Alrighty, Skargus, Gragbar, treachery, evidence, position, rankin', trouble · hunt |
| event\_say · 6>11 | player:GetFaction(NPC) \< 3 → e.message:findi("evidence") and player:HasItem(5728) | [L12 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v0/a_goblin_traitor.lua#L12) Gragbar, Iksar, Cabilis, Skargus, Sarnak, Frontier, Off, continuing, mountains, evidence, terrible, sellin' · request, hunt, directions • QuestReward Traitor's note #6472 |
| event\_trade · 20>21 | player:GetFaction(NPC) \< 3 → Di'zok Signet of Service #5728 | [L22 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v0/a_goblin_traitor.lua#L22) \[plan\] · Itbe, Skargus, relieved, respect, service, signet, though · question • QuestReward Di'zok Signet of Service #5728 • set\_global "RegalBandBathezid", "1", 5, "Y1" |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07651

**an angry goblin** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v0/an_angry_goblin.lua)

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6>8 | player:HasItem(5728) → e.message:findi("hail") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v0/an_angry_goblin.lua#L9) miserable, evidence, promised, closely, fading · request, standing, question |
| event\_trade · 17 | Report to Skargus #6474 | [L19 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v0/an_angry_goblin.lua#L19) Skargus, Follow, Skargus's, chamber, triumph, needed, report, chief · request, conflict • start 134 • QuestReward exp 50000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_waypoint\_arrive · 27 | e.wp == 11 | [L28 Shout](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v0/an_angry_goblin.lua#L28) Skargus, Even, slave-trading, traitor, report, taking, chief • unique\_spawn Warlord\_Skargus · 81126, 0, 0, NPC.X, NPC.Y, NPC.Z, 250 • depop\_with\_timer |

## I07652

**an enslaved iksar** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v0/an_enslaved_iksar.lua)

NPC candidates 81127

**Inputs** · hail / Vok Na Zov / kaesora library / stupendous contraption / contraption needle / pen keys

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v0/an_enslaved_iksar.lua#L5) beating, broken, severe, spirit, looks |
| event\_say · 6 | e.message:findi("Vok Na Zov") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v0/an_enslaved_iksar.lua#L7) \[Kaesora Library / Stupendous Contraption\] · Forget, Kaesora, Library, Stupendous, Contraption, Cabilis, Arch, Duke, decipher, explorer, readable, believe, machine · request |
| event\_say · 8 | e.message:findi("kaesora library") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v0/an_enslaved_iksar.lua#L9) \[Vok Na Zov\] · Kaesora, Vok, Zov, discovered, dangerous, actually, location, ancient · question |
| event\_say · 10 | e.message:findi("stupendous contraption") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v0/an_enslaved_iksar.lua#L11) \[Scrolls of Vok Na Zov / contraption needle\] · Droga, Scrolls, Vok, Zov, Luckily, contraption, legendary, decipher, journies, leearned |
| event\_say · 12 | e.message:findi("contraption needle") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v0/an_enslaved_iksar.lua#L13) \[Stupendous Contraption / pen keys\] · Stupendous, Contraption, machine, operate, needle, piece, won't · request |
| event\_say · 14 | e.message:findi("pen keys") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v0/an_enslaved_iksar.lua#L15) \[contraption needle\] · Pen, 1, contraption, needle, number, gates, both · request, directions |
| event\_trade · 24 | Stone Key #12708 + Bone Key #12712 + Bone Necklace #12713 | [L25 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v0/an_enslaved_iksar.lua#L25) contraption, escapes, freedom, needle, speaks · request, gratitude • QuestReward Coarse Iron Needle #12714 · exp 2000 • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07639

**an Iksar slave** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v0/81182.lua)

NPC candidates 81182

**Inputs** · hail / veltar / rinmark sent me / coppernickel

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v0/81182.lua#L3) definitely, unfamiliar, different, shackles, design |
| event\_say · 4 | e.message:findi("veltar") | [L5 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v0/81182.lua#L5) \[sent\] · shines, soiled, glint, face, hope · directions, question |
| event\_say · 6 | e.message:findi("rinmark sent me") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v0/81182.lua#L7) \[coppernickel key\] · coppernickel, required, shackles, release, shackle · request, directions, gratitude |
| event\_say · 8 | e.message:findi("coppernickel") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v0/81182.lua#L9) Part, chattering, recognized, overheard, remainder, combined |
| event\_trade · 18 | Coppernickel Key #12839 + Shackle of Bronze #4195 + Shackle of Copper #4194 | [L19 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v0/81182.lua#L19) coppernickel, darkness, shackles, removes, shackle • QuestReward Shackle of Steel #4196 · XP 10000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07640

**an Iksar slave** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v0/81184.lua)

NPC candidates 81184

**Inputs** · hail / name / veltar

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v0/81184.lua#L3) thoughts, covered, goblin, shakes, grime |
| event\_say · 4 | e.message:findi("name") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v0/81184.lua#L5) Digalis |
| event\_say · 6 | e.message:findi("veltar") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v0/81184.lua#L7) Digalis, Cabilis, mystic, asked, since |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07645

**Brother Hayle** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v0/Brother_Hayle.lua)

**Inputs** · hail / free \| help / rodcet / here \| cell / proof of nobility / xicotl

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v0/Brother_Hayle.lua#L3) Splitpaws, Rodcet, Nife, behind, fierce, cells, guide, light |
| event\_say · 4 | e.message:findi("free") or e.message:findi("help") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v0/Brother_Hayle.lua#L5) Rodcet, Nife, goodness, beacon, beasts, become, rescue |
| event\_say · 6 | e.message:findi("rodcet") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v0/Brother_Hayle.lua#L7) Rodcet, Nife, Prime, Healer, converted, creatures, martyrdom, executed, believe |
| event\_say · 8 | e.message:findi("here") or e.message:findi("cell") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v0/Brother_Hayle.lua#L9) Rodcet, Nife, converting, disciples, captured, believe, process · conflict |
| event\_say · 10>11 | e.message:findi("proof of nobility") → player:GetModCharacterFactionLevel(NPC.PrimaryFaction) \>= 750 | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v0/Brother_Hayle.lua#L12) \[Xicotl\] · Testimony, Truth, Sword, Faith, Soulfire, Hall, Xicotl, returned, finally, require, battle, earned · gratitude |
| event\_say · 10>13 | e.message:findi("proof of nobility") → player:GetModCharacterFactionLevel(NPC.PrimaryFaction) \>= 0 | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v0/Brother_Hayle.lua#L14) Temple, Life, entrusted, delicate, members, friend, matter |
| event\_say · 10>15 | e.message:findi("proof of nobility") → otherwise | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v0/Brother_Hayle.lua#L16) Until, Temple, Life, unwelcome, disgusts, presence, yourself, change |
| event\_say · 18>19 | e.message:findi("xicotl") → player:GetModCharacterFactionLevel(NPC.PrimaryFaction) \>= 0 | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v0/Brother_Hayle.lua#L20) Xicotl, Soulfire, Temple, Life, Mistmoore, Woe, Rodcet, Nife, shadowknight, frequently, attempted, attempt, invited |
| event\_say · 18>21 | e.message:findi("xicotl") → otherwise | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v0/Brother_Hayle.lua#L22) Until, Temple, Life, unwelcome, disgusts, presence, yourself, change |
| event\_trade · 33 | Temple Summons #18927 | [L34 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v0/Brother_Hayle.lua#L34) Temple, Life, Prime, Healer, Rodcet, Nife, Turn, Tyokan, Safe, strength, commune, journey, finish, needed · request, directions, gratitude, question • Faction Priests of Life #341 20 • Faction Knights of Thunder #280 6 • Faction Guards of Qeynos #262 10 • Faction Bloodsabers #221 -5 • Faction Antonius Bayle #219 3 • QuestReward T.O.L. 2020 #13306 · exp 1000 |
| event\_trade · 42 | Sealed Note #18936 | [L43 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v0/Brother_Hayle.lua#L43) \[proof of nobility\] · Finally, Ariska, Soulfire, Per, Ariska's, Temple, Life, Hall, Truth, nobility, retrieve, degree, knight, orders · request • Faction Priests of Life #341 10 • Faction Knights of Thunder #280 3 • Faction Guards of Qeynos #262 5 • Faction Bloodsabers #221 -2 • Faction Antonius Bayle #219 1 • QuestReward Note #18937 · XP 200 · coin 0c 0s 0g 0p |
| event\_trade · 52 | Note #18937 + Brilliant Sword of Faith #13947 + Testimony #18828 + Glowing Sword Hilt #12197 |  |
| event\_trade · 52>53 | Note #18937 + Brilliant Sword of Faith #13947 + Testimony #18828 + Glowing Sword Hilt #12197 → player:GetModCharacterFactionLevel(NPC.PrimaryFaction) \>= 750 | [L54 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v0/Brother_Hayle.lua#L54) Soulfire, Rodcet, Nife, Marr, shadowknights, necromancers, yourself, trapped, called · standing • Faction Priests of Life #341 100 • Faction Knights of Thunder #280 30 • Faction Guards of Qeynos #262 50 • Faction Bloodsabers #221 -25 • Faction Antonius Bayle #219 15 • QuestReward SoulFire #5504 · exp 10000 |
| event\_trade · 52>61 | Note #18937 + Brilliant Sword of Faith #13947 + Testimony #18828 + Glowing Sword Hilt #12197 → otherwise | [L62 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v0/Brother_Hayle.lua#L62) Until, Temple, Life, unwelcome, disgusts, presence, yourself, change |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07646

**Eejag** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v0/Eejag.lua)

NPC candidates 27119

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity NPC.X-50, NPC.X+50, NPC.Y-50, NPC.Y+50 |
| event\_spawn · - | — | [L3 Shout](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v0/Eejag.lua#L3) Celestial, Fist, challenging, challenger, challenge, crushing, imbecile · question |
| event\_enter · 7 | player:Class() == "Monk" | attack player.Name |

## I07653

**goblin runner** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v0/goblin_runner.lua)

See the source for control flow or shared behavior.

## I07654

**goblin scout** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v0/goblin_scout.lua)

See the source for control flow or shared behavior.

## I07647

**Tizina** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v0/Tizina.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 4 | gold 50 | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v0/Tizina.lua#L6) Since, Tarn, Visilin, High, bloodstone, library, gloves, given, magic · request, trade • QuestReward Enchanted Gloves #2354 · XP 1 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07648

**Warlord Skargus** · trade, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v0/Warlord_Skargus.lua)

NPC candidates 81126, 92185

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 600000 |
| event\_timer · - | — | depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |

