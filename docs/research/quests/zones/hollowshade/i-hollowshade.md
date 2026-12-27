# Hollowshade Moor · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a furious owlbear](#i03051) · [a grimling chieftain](#i03033) · [a grimling invader](#i03052) · [a sonic wolf fiend](#i03053) · [Ahom Guzhin](#i03035) · [Alladnu Araihse](#i03036) · [an owlbear screechmaw](#i03034) · [Dreadmaw Wolfkin](#i03023) · [Eternal Animist Mikkily](#i03037) · [Eternal Animist Nudulk](#i03038) · [Eternal Animist Nyrash](#i03039) · [Eternal Animist Ukki](#i03040) · [Eternal Animist Wikaq](#i03041) · [Gamali](#i03042) · [Ghowlik](#i03024) · [Gnarlick](#i03025) · [Gniktar Grinwit](#i03026) · [Grum No Eyes](#i03027) · [Guard Kliknaw](#i03043) · [Guard Rawkkun](#i03044) · [Kerr Tiparr](#i03045) · [player](#i03054) · [Prince Garzemort](#i03028) · [Rittuh Purrik](#i03046) · [Scarflank](#i03029) · [Sergeant Tylah](#i03047) · [Skriat Chakku](#i03030) · [Skriat Chee](#i03031) · [Skrietat Chu](#i03032) · [Tokk Smippah](#i03048) · [Tolah Rakknak](#i03049) · [War Trigger](#i03050)

## I03051

**a furious owlbear** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hollowshade/a_furious_owlbear.lua)

NPC candidates 166139

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_waypoint\_arrive · 7 | (e.wp \>= 14 and grid == 201) or (e.wp \>= 16 and grid == 301) | signal War\_Trigger · 166257, 11 |
| event\_waypoint\_arrive · 9 | (e.wp \>= 14 and grid == 102) or (e.wp \>= 13 and grid == 302) | signal War\_Trigger · 166257, 21 |
| event\_waypoint\_arrive · 11 | (e.wp \>= 15 and grid == 103) or (e.wp \>= 12 and grid == 203) | signal War\_Trigger · 166257, 31 |

## I03033

**a grimling chieftain** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hollowshade/%2523a_grimling_chieftain.lua)

NPC candidates 166211

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | signal War\_Trigger · 166257, 9 |

## I03052

**a grimling invader** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hollowshade/a_grimling_invader.lua)

NPC candidates 166266

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_waypoint\_arrive · 7 | (e.wp \>= 14 and grid == 201) or (e.wp \>= 16 and grid == 301) | signal War\_Trigger · 166257, 13 |
| event\_waypoint\_arrive · 9 | (e.wp \>= 14 and grid == 102) or (e.wp \>= 13 and grid == 302) | signal War\_Trigger · 166257, 23 |
| event\_waypoint\_arrive · 11 | (e.wp \>= 15 and grid == 103) or (e.wp \>= 12 and grid == 203) | signal War\_Trigger · 166257, 33 |

## I03053

**a sonic wolf fiend** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hollowshade/a_sonic_wolf_fiend.lua)

NPC candidates 166091

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_waypoint\_arrive · 7 | (e.wp \>= 14 and grid == 201) or (e.wp \>= 16 and grid == 301) | signal War\_Trigger · 166257, 12 |
| event\_waypoint\_arrive · 9 | (e.wp \>= 14 and grid == 102) or (e.wp \>= 13 and grid == 302) | signal War\_Trigger · 166257, 22 |
| event\_waypoint\_arrive · 11 | (e.wp \>= 15 and grid == 103) or (e.wp \>= 12 and grid == 203) | signal War\_Trigger · 166257, 32 |

## I03035

**Ahom Guzhin** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hollowshade/Ahom_Guzhin.lua)

NPC candidates 166007

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hollowshade/Ahom_Guzhin.lua#L3) Journeyman's, Cloak, completely, converse, poorly, place, quick |
| event\_trade · 9 | Cloak of the Dar Khura Journeyman #6267 | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hollowshade/Ahom_Guzhin.lua#L10) Time, journeyman, remember, becomes, haven't, seasons • [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hollowshade/Ahom_Guzhin.lua#L11) Historian, Sharar, beginning, displayed, valuable, bravery, journal · request, gratitude, warning, question • SummonItem Cloak of the Dar Khura Journeyman #6267 • QuestReward Ahom's Journal #8466 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 14 | Cloak of the Dar Khura Journeyman #6267 | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hollowshade/Ahom_Guzhin.lua#L15) Time, journeyman, remember, becomes, haven't, seasons • [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hollowshade/Ahom_Guzhin.lua#L16) Historian, Sharar, beginning, displayed, valuable, bravery, journal · request, gratitude, warning, question • SummonItem Cloak of the Jharin Journeyman #6159 • QuestReward Ahom's Journal #8466 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 19 | Cloak of the Khala Dun Journeyman #6222 | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hollowshade/Ahom_Guzhin.lua#L20) Time, journeyman, remember, becomes, haven't, seasons • [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hollowshade/Ahom_Guzhin.lua#L21) Historian, Sharar, beginning, displayed, valuable, bravery, journal · request, gratitude, warning, question • SummonItem Cloak of the Khala Dun Journeyman #6222 • QuestReward Ahom's Journal #8466 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 24 | Cloak of the Khati Sha Journeyman #6184 | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hollowshade/Ahom_Guzhin.lua#L25) Time, journeyman, remember, becomes, haven't, seasons • [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hollowshade/Ahom_Guzhin.lua#L26) Historian, Sharar, beginning, displayed, valuable, bravery, journal · request, gratitude, warning, question • SummonItem Cloak of the Khati Sha Journeyman #6184 • QuestReward Ahom's Journal #8466 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 29 | Cloak of the Taruun Journeyman #6275 | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hollowshade/Ahom_Guzhin.lua#L30) Time, journeyman, remember, becomes, haven't, seasons • [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hollowshade/Ahom_Guzhin.lua#L31) Historian, Sharar, beginning, displayed, valuable, bravery, journal · request, gratitude, warning, question • SummonItem Cloak of the Taruun Journeyman #6275 • QuestReward Ahom's Journal #8466 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03036

**Alladnu Araihse** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hollowshade/Alladnu_Araihse.lua)

NPC candidates 166230

**Inputs** · hail \| beast\_epic \| 21 / hail \| beast\_epic \| 22 / ready \| beast\_epic \| 22

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") and qglobals\["beast\_epic"\] == "21" and started\_event==0 | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hollowshade/Alladnu_Araihse.lua#L8) Savage, Lord's, Totem, Muada, commander, journey, proceed, spirits, imbued · request, directions, question |
| event\_say · 9 | e.message:findi("hail") and qglobals\["beast\_epic"\] == "22" and started\_event==0 | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hollowshade/Alladnu_Araihse.lua#L10) Follow, journey, embark, final, steps · directions · variable • MoveTo 1809, -1050, -108, 90, true • set\_timer "startevent", 75\*1000 |
| event\_say · 15 | e.message:findi("ready") and qglobals\["beast\_epic"\] == "22" and finished\_event==1 | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hollowshade/Alladnu_Araihse.lua#L16) Travel, finished, journey, service, spirits, life's · directions • [L19 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hollowshade/Alladnu_Araihse.lua#L19) 10, ability, gained, points • QuestReward ? #57054 · exp 50000 • set\_global "beast\_epic", "23", 5, "F" • set\_timer "depop", 15\*1000 |
| event\_trade · 28 | ? #52911 + ? #57053 | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hollowshade/Alladnu_Araihse.lua#L30) Follow, journey, embark, final, steps · directions · variable • set\_global "beast\_epic", "22", 5, "F" • MoveTo 1809, -1050, -108, 90, true • set\_timer "startevent", 60\*1000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_timer · 40 | e.timer=="startevent" | [L42 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hollowshade/Alladnu_Araihse.lua#L42) moment, wait • stop\_timer "startevent" • set\_timer "event1", 15\*100 |
| event\_timer · 44 | e.timer=="event1" | [L46 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hollowshade/Alladnu_Araihse.lua#L46) spirits, ascend, begins, closes, growl • stop\_timer "event1" • set\_timer "ukki", 15\*1000 • set\_timer "nyrash", 45\*1000 • set\_timer "nudulk", 75\*1000 • set\_timer "mikkily", 105\*1000 • set\_timer "wiqak", 135\*1000 • set\_timer "zemote", 185\*1000 • set\_timer "endevent", 200\*1000 |
| event\_timer · 54 | e.timer=="ukki" | stop\_timer "ukki" • spawn2 Eternal\_Animist\_Ukki · 166297, 0, 0, 1785, -1058, -110.3, 96 • signal Eternal\_Animist\_Ukki · 166297, 1, 15 |
| event\_timer · 58 | e.timer=="nyrash" | stop\_timer "nyrash" • spawn2 Eternal\_Animist\_Nyrash · 166296, 0, 0, 1814, -1016, -102, 262 • signal Eternal\_Animist\_Nyrash · 166296, 1, 15 |
| event\_timer · 62 | e.timer=="nudulk" | stop\_timer "nudulk" • spawn2 Eternal\_Animist\_Nudulk · 166299, 0, 0, 1817, -1078.5, -109, 484 • signal Eternal\_Animist\_Nudulk · 166299, 1, 15 |
| event\_timer · 66 | e.timer=="mikkily" | stop\_timer "mikkily" • spawn2 Eternal\_Animist\_Mikkily · 166295, 0, 0, 1836, -1047, -107.5, 374 • signal Eternal\_Animist\_Mikkily · 166295, 1, 15 |
| event\_timer · 70 | e.timer=="wiqak" | stop\_timer "wiqak" • spawn2 Eternal\_Animist\_Wikaq · 166298, 0, 0, 1791, -1027, -104.6, 196 • signal Eternal\_Animist\_Wikaq · 166298, 1, 15 |
| event\_timer · 74 | e.timer=="zemote" | [L76 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hollowshade/Alladnu_Araihse.lua#L76) Sahteb, Mahlni, creatures, approval, restless, harmony, passing • stop\_timer "zemote" |
| event\_timer · 77 | e.timer=="endevent" | [L79 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hollowshade/Alladnu_Araihse.lua#L79) \[ready\] · Savage, Lord's, Totem, Norrath, beastlords, understand, represent, respected, bestowed · question · variable • [L79 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hollowshade/Alladnu_Araihse.lua#L79) ready • stop\_timer "endevent" • set\_timer "depop", 300\*1000 |
| event\_timer · 82 | otherwise | depop\_all 166295 • depop\_all 166296 • depop\_all 166297 • depop\_all 166298 • depop\_all 166299 • depop\_with\_timer • depop |

## I03034

**an owlbear screechmaw** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hollowshade/%2523an_owlbear_screechmaw.lua)

NPC candidates 166064

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | signal War\_Trigger · 166257, 7 |

## I03023

**Dreadmaw Wolfkin** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hollowshade/%2523Dreadmaw_Wolfkin.lua)

NPC candidates 166246

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | signal War\_Trigger · 166257, 2 |

## I03037

**Eternal Animist Mikkily** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hollowshade/Eternal_Animist_Mikkily.lua)

NPC candidates 166295

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 2 | e.signal==1 | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hollowshade/Eternal_Animist_Mikkily.lua#L3) Aye, Grand, barbarians, determined, challenge, finally, problem · request |

## I03038

**Eternal Animist Nudulk** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hollowshade/Eternal_Animist_Nudulk.lua)

NPC candidates 166299

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 2 | e.signal==1 | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hollowshade/Eternal_Animist_Nudulk.lua#L3) Dat, problems, restored, animist, spirits, almost |

## I03039

**Eternal Animist Nyrash** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hollowshade/Eternal_Animist_Nyrash.lua)

NPC candidates 166296

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 2 | e.signal==1 | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hollowshade/Eternal_Animist_Nyrash.lua#L3) Vah, Shir, tremendous, blessings, becoming, pleasure, spirits · directions, standing |

## I03040

**Eternal Animist Ukki** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hollowshade/Eternal_Animist_Ukki%2520.lua)

NPC candidates 166297

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 2 | e.signal==1 | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hollowshade/Eternal_Animist_Ukki%2520.lua#L3) beastlord, mastering, troubles, mastery, watched · directions |

## I03041

**Eternal Animist Wikaq** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hollowshade/Eternal_Animist_Wikaq.lua)

NPC candidates 166298

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 2 | e.signal==1 | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hollowshade/Eternal_Animist_Wikaq.lua#L3) beastsss, blessing, teaching, eternal, lordsss · request |

## I03042

**Gamali** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hollowshade/Gamali.lua)

NPC candidates 166090

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hollowshade/Gamali.lua#L5) Glances, grunts, moment, toward, turns, water |
| event\_trade · 11 | Bottle #16598 | [L12 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hollowshade/Gamali.lua#L12) bottle, liquid, clear, fills, leans • [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hollowshade/Gamali.lua#L13) Merchant, Ahlam, distance, errands, quality, staring, assure · standing, question • QuestReward Bottle of fresh water #31761 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 15 | Bottle #16598 + Bottle #16598 | [L16 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hollowshade/Gamali.lua#L16) bottle, liquid, clear, fills, leans • [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hollowshade/Gamali.lua#L17) Merchant, Ahlam, distance, errands, quality, staring, assure · standing, question • SummonItem Bottle of fresh water #31761 • QuestReward Bottle of fresh water #31761 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 20 | Bottle #16598 + Bottle #16598 + Bottle #16598 | [L21 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hollowshade/Gamali.lua#L21) bottle, liquid, clear, fills, leans • [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hollowshade/Gamali.lua#L22) Merchant, Ahlam, distance, errands, quality, staring, assure · standing, question • SummonItem Bottle of fresh water #31761 • SummonItem Bottle of fresh water #31761 • QuestReward Bottle of fresh water #31761 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 26 | Bottle #16598 + Bottle #16598 + Bottle #16598 + Bottle #16598 | [L27 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hollowshade/Gamali.lua#L27) bottle, liquid, clear, fills, leans • [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hollowshade/Gamali.lua#L28) Merchant, Ahlam, distance, errands, quality, staring, assure · standing, question • SummonItem Bottle of fresh water #31761 • SummonItem Bottle of fresh water #31761 • SummonItem Bottle of fresh water #31761 • QuestReward Bottle of fresh water #31761 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03024

**Ghowlik** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hollowshade/%2523Ghowlik.lua)

NPC candidates 166153

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | signal War\_Trigger · 166257, 5 |

## I03025

**Gnarlick** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hollowshade/%2523Gnarlick.lua)

NPC candidates 166275

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | signal War\_Trigger · 166257, 1000 |

## I03026

**Gniktar Grinwit** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hollowshade/%2523Gniktar_Grinwit.lua)

NPC candidates 166261

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | signal War\_Trigger · 166257, 3 |

## I03027

**Grum No Eyes** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hollowshade/%2523Grum_No_Eyes.lua)

NPC candidates 166240

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | signal War\_Trigger · 166257, 6 |

## I03043

**Guard Kliknaw** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hollowshade/Guard_Kliknaw.lua)

NPC candidates 166078

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | signal War\_Trigger · 166257, 101 |
| event\_signal · 9 | e.signal == 99 and NPC.X \< 2200 | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hollowshade/Guard_Kliknaw.lua#L10) Lead • start 99 |
| event\_signal · 14 | e.signal == 100 and NPC.X \> 2200 | start 100 |
| event\_waypoint\_arrive · 20 | e.wp \>= 5 and NPC.Grid == 99 | move\_to 2644, 1191, 145, 180, true |
| event\_waypoint\_arrive · 24 | e.wp \>= 5 and NPC.Grid == 100 | move\_to NPC.SpawnPointX, NPC.SpawnPointY, NPC.SpawnPointZ, NPC.SpawnPointH, true |
| event\_trade · 34>35 | quests → Daily Status Report #6220 | [L36 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hollowshade/Guard_Kliknaw.lua#L36) Head, didn't, moment, pretty, report, count · request • Faction Scarecrow #132 10 • QuestReward Daily Status Report #6221 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · 40 | otherwise | [L41 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hollowshade/Guard_Kliknaw.lua#L41) Apologies, invasion, friend, trade, watch, fort |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03044

**Guard Rawkkun** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hollowshade/Guard_Rawkkun.lua)

NPC candidates 166079

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | signal War\_Trigger · 166257, 101 |
| event\_signal · 9 | e.signal == 99 and NPC.X \< 2200 | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hollowshade/Guard_Rawkkun.lua#L10) merchants, better • start 99 |
| event\_signal · 14 | e.signal == 100 and NPC.X \> 2200 | start 100 |
| event\_waypoint\_arrive · 20 | e.wp \>= 5 and NPC.Grid == 99 | move\_to 2650, 1255, 143.12, 180, true |
| event\_waypoint\_arrive · 24 | e.wp \>= 5 and NPC.Grid == 100 | move\_to NPC.SpawnPointX, NPC.SpawnPointY, NPC.SpawnPointZ, NPC.SpawnPointH, true |
| event\_trade · 34>35 | quests → Daily Status Report #6220 | [L36 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hollowshade/Guard_Rawkkun.lua#L36) Head, didn't, moment, pretty, report, count · request • Faction Scarecrow #132 10 • QuestReward Daily Status Report #6221 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · 40 | otherwise | [L41 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hollowshade/Guard_Rawkkun.lua#L41) Apologies, invasion, friend, trade, watch, fort |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03045

**Kerr Tiparr** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hollowshade/Kerr_Tiparr.lua)

NPC candidates 166083

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | signal War\_Trigger · 166257, 101 |
| event\_say · 9 | e.message:findi("Hail") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hollowshade/Kerr_Tiparr.lua#L10) Vah, Shir, traveller, anything, consider, training, enables · greeting, trade |
| event\_signal · 15 | e.signal == 99 and NPC.X \< 2200 | start 99 |
| event\_signal · 19 | e.signal == 100 and NPC.X \> 2200 | start 100 |
| event\_waypoint\_arrive · 25 | e.wp \>= 5 and NPC.Grid == 99 | move\_to 2722, 1172, 135, 220, true |
| event\_waypoint\_arrive · 29 | e.wp \>= 5 and NPC.Grid == 100 | move\_to NPC.SpawnPointX, NPC.SpawnPointY, NPC.SpawnPointZ, NPC.SpawnPointH, true |
| event\_trade · 39>40 | quests → Pot of Spicy Fish Stew #5566 | [L41 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hollowshade/Kerr_Tiparr.lua#L41) delicious, thanks, empty, bowl · gratitude · variable • QuestReward Empty Stew Bowl #5567 · XP 0 · coin 0c 0s 4g 0p |
| event\_trade · 44 | otherwise | [L45 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hollowshade/Kerr_Tiparr.lua#L45) Apologies, friend, return, fort, wait · request |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03054

**player** · shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hollowshade/player.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_enter\_zone · - | — | signal War\_Trigger · 166257, 999 |

## I03028

**Prince Garzemort** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hollowshade/%2523Prince_Garzemort.lua)

NPC candidates 166277

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | signal War\_Trigger · 166257, 1000 |

## I03046

**Rittuh Purrik** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hollowshade/Rittuh_Purrik.lua)

NPC candidates 166081

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | signal War\_Trigger · 166257, 101 |
| event\_say · 9 | e.message:findi("Hail") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hollowshade/Rittuh_Purrik.lua#L10) Stock, grimlings, tortured, already, evening, husband · question · variable |
| event\_signal · 15 | e.signal == 99 and NPC.X \< 2200 | start 99 |
| event\_signal · 19 | e.signal == 100 and NPC.X \> 2200 | start 100 |
| event\_waypoint\_arrive · 25 | e.wp \>= 5 and NPC.Grid == 99 | move\_to 2680, 1171, 134, 240, true |
| event\_waypoint\_arrive · 29 | e.wp \>= 5 and NPC.Grid == 100 | move\_to NPC.SpawnPointX, NPC.SpawnPointY, NPC.SpawnPointZ, NPC.SpawnPointH, true |
| event\_trade · 39>40 | quests → Folded Note #5573 | [L41 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hollowshade/Rittuh_Purrik.lua#L41) Looks, rockhopper, backpack, gather, tails, fill · request, question · variable • QuestReward Rough Leather Backpack #17609 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 39>43 | quests → Bag of Tails #5582 | [L44 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hollowshade/Rittuh_Purrik.lua#L44) You're, Miann, She'll, considering, training, citizen, padding, pleased · request • Faction Scarecrow #132 5 • QuestReward Exaggerated Report #5577 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 48 | otherwise | [L49 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hollowshade/Rittuh_Purrik.lua#L49) Apologies, friend, return, fort, wait · request |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03029

**Scarflank** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hollowshade/%2523Scarflank.lua)

NPC candidates 166092

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | signal War\_Trigger · 166257, 8 |

## I03047

**Sergeant Tylah** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hollowshade/Sergeant_Tylah.lua)

NPC candidates 166080

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | signal War\_Trigger · 166257, 101 |
| event\_say · 9 | e.message:findi("Hail") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hollowshade/Sergeant_Tylah.lua#L10) rockhopper, favorite, boiled, happen, hungry · question · variable |
| event\_signal · 15 | e.signal == 99 and NPC.X \< 2200 | [L16 Shout](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hollowshade/Sergeant_Tylah.lua#L16) Guards, Grab, Shar, Vahl, Hurry, merchants, retreat, battle, carry • start 99 |
| event\_signal · 20 | e.signal == 100 and NPC.X \> 2200 | [L22 Shout](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hollowshade/Sergeant_Tylah.lua#L22) March, defeated, invaders, onward • start 100 |
| event\_waypoint\_arrive · 27 | e.wp \>= 5 and NPC.Grid == 99 | [L31 Shout](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hollowshade/Sergeant_Tylah.lua#L31) Guard, Shar, Vahl, advance, further • move\_to 2637, 1226, 143.12, 180, true |
| event\_waypoint\_arrive · 32 | e.wp \>= 5 and NPC.Grid == 100 | move\_to NPC.SpawnPointX, NPC.SpawnPointY, NPC.SpawnPointZ, NPC.SpawnPointH, true |
| event\_trade · 42>43 | quests → Boiled Rockhopper Egg #3457 + Boiled Rockhopper Egg #3457 + Boiled Rockhopper Egg #3457 + Boiled Rockhopper Egg #3457 | [L44 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hollowshade/Sergeant_Tylah.lua#L44) Delicious, yourself, acrylia, devours, spirits, trouble · directions, trade · variable • QuestReward Acrylia Flakes #3459 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 47 | otherwise | [L48 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hollowshade/Sergeant_Tylah.lua#L48) Apologies, invasion, friend, trade, watch, fort |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03030

**Skriat Chakku** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hollowshade/%2523Skriat_Chakku.lua)

NPC candidates 166235

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | signal War\_Trigger · 166257, 1000 |

## I03031

**Skriat Chee** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hollowshade/%2523Skriat_Chee.lua)

NPC candidates 166214

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | signal War\_Trigger · 166257, 4 |

## I03032

**Skrietat Chu** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hollowshade/%2523Skrietat_Chu.lua)

NPC candidates 166144

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | signal War\_Trigger · 166257, 1 |

## I03048

**Tokk Smippah** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hollowshade/Tokk_Smippah.lua)

NPC candidates 166082

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | signal War\_Trigger · 166257, 101 |
| event\_spawn · - | — | set\_timer 'idle\_chat', math.random(10, 60) \* 60 \* 1000 |
| event\_timer · - | — | stop\_timer e.timer |
| event\_timer · 11 | e.timer == 'idle\_chat' | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hollowshade/Tokk_Smippah.lua#L12) aftermath, sergeant, feeding, endure, realm · directions, question • set\_timer 'idle\_chat', math.random(10, 60) \* 60 \* 1000 |
| event\_say · 18 | e.message:findi("Hail") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hollowshade/Tokk_Smippah.lua#L19) Tokk, grimling, merchant, together, weren't, working · greeting, question · variable |
| event\_signal · 24 | e.signal == 99 and NPC.X \< 2200 | start 99 |
| event\_signal · 28 | e.signal == 100 and NPC.X \> 2200 | start 100 |
| event\_waypoint\_arrive · 34 | e.wp \>= 5 and NPC.Grid == 99 | move\_to 2722, 1285, 134, 170, true |
| event\_waypoint\_arrive · 38 | e.wp \>= 5 and NPC.Grid == 100 | move\_to NPC.SpawnPointX, NPC.SpawnPointY, NPC.SpawnPointZ, NPC.SpawnPointH, true |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03049

**Tolah Rakknak** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hollowshade/Tolah_Rakknak.lua)

NPC candidates 166084

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | signal War\_Trigger · 166257, 101 |
| event\_say · 9 | e.message:findi("Hail") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hollowshade/Tolah_Rakknak.lua#L10) Tolah, considering, shopping, always, peruse, prices · request, directions, greeting · variable |
| event\_signal · 15 | e.signal == 99 and NPC.X \< 2200 | start 99 |
| event\_signal · 19 | e.signal == 100 and NPC.X \> 2200 | start 100 |
| event\_waypoint\_arrive · 25 | e.wp \>= 5 and NPC.Grid == 99 | move\_to 2681, 1285, 145, 140, true |
| event\_waypoint\_arrive · 29 | e.wp \>= 5 and NPC.Grid == 100 | move\_to NPC.SpawnPointX, NPC.SpawnPointY, NPC.SpawnPointZ, NPC.SpawnPointH, true |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03050

**War Trigger** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hollowshade/War_Trigger.lua)

NPC candidates 166257

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | reset\_zone reset\_zone |
| event\_timer · - | — | stop\_timer e.timer |
| event\_timer · 20>21 | e.timer == 'check\_attack' → not check\_attackers() | attack\_cycle attack\_cycle |
| event\_timer · 20>23 | e.timer == 'check\_attack' → otherwise | set\_timer 'check\_attack', 60 \* 1000 |
| event\_timer · 27 | e.timer == 'reset' or e.timer == 'idle\_reset' | reset\_zone reset\_zone |
| event\_timer · 30 | e.timer == 'next\_attack' | determine\_race determine\_race camp • initiate\_attack initiate\_attack camp, race |
| event\_timer · 37 | e.timer == 'current\_attack' | attack\_cycle attack\_cycle |
| event\_timer · 40 | e.timer == 'war\_win' | determine\_race determine\_race 1 • process\_cond process\_cond conditions |
| event\_signal · 48>52 | e.signal \< 10 → not event\_started | set\_timer 'next\_attack', 60 \* 1000 |
| event\_signal · 48 | e.signal \< 10 | stop\_timer 'idle\_reset' • set\_timer 'idle\_reset', 48 \* 60 \* 60 \* 1000 |
| event\_signal · 57 | e.signal \> 10 and e.signal \< 35 | takeover takeover math.floor(e.signal / 10), e.signal % 10 • attack\_cycle attack\_cycle |
| event\_signal · 62>63 | e.signal == 101 → conditions\[11\] == 1 or conditions\[12\] == 1 or conditions\[13\] == 1 | clear\_fort clear\_fort |
| event\_signal · 67 | e.signal == 999 and not players and event\_started | attack\_cycle attack\_cycle |
| event\_signal · 70 | e.signal == 1000 | set\_timer 'reset', math.random(5) \* 60 \* 1000 |
| attack\_cycle · - | — | stop\_timer 'current\_attack' |
| attack\_cycle · - | — | stop\_timer 'check\_attack' |
| attack\_cycle · - | — | attack\_cleanup attack\_cleanup |
| attack\_cycle · 79 | players | set\_timer 'next\_attack', math.random(5) \* 60 \* 1000 |
| initiate\_attack · 101 | race ~= determine\_race(tar+i) | process\_attack process\_attack tar+i, tar • process\_emote process\_emote determine\_race(tar+i), tar, race • determine\_race determine\_race tar+i • set\_timer 'current\_attack', 15 \* 60 \* 1000 • set\_timer 'check\_attack', 60 \* 1000 |
| process\_attack · - | — | parse parse ac |
| process\_attack · - | — | parse parse dc |
| process\_attack · - | — | determine\_race determine\_race atk\_camp |
| process\_attack · - | — | determine\_race determine\_race def\_camp |
| process\_attack · - | — | spawn2 attackers\[atk\_race\], grid, 0, locs\[atk\_camp\]\[i\]\[1\], locs\[atk\_camp\]\[i\]\[2\], locs\[atk\_camp\]\[i\]\[3\], locs\[atk\_camp\]\[i\]\[4\] |
| process\_attack · 137 | determine\_race(6-atk\_camp-def\_camp) ~= def\_race | spawn2 defenders\[def\_race\], 0, 0, locs\[def\_camp\]\[i\]\[1\], locs\[def\_camp\]\[i\]\[2\], locs\[def\_camp\]\[i\]\[3\], locs\[def\_camp\]\[i\]\[4\] |
| takeover · - | — | parse parse camp |
| takeover · - | — | process\_cond process\_cond conditions |
| takeover · - | — | check\_war\_win check\_war\_win |
| check\_war\_win · 160 | determine\_race(1) == determine\_race(2) and determine\_race(2) == determine\_race(3) | set\_timer 'war\_win', math.random(5) \* 60 \* 1000 • clear\_fort clear\_fort • stop\_timer 'idle\_reset' • set\_timer 'idle\_reset', 48 \* 60 \* 60 \* 1000 |
| clear\_fort · - | — | signal v, 99 |
| process\_emote · - | — | [L189 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hollowshade/War_Trigger.lua#L189) Somewhere, Owlbear, boulders, distance, sharpen, claws |
| process\_emote · - | — | [L190 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hollowshade/War_Trigger.lua#L190) Frenzied, howling, aspect, taking, angry, every |
| process\_emote · - | — | [L191 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hollowshade/War_Trigger.lua#L191) Hollowshade, Grimlings, preparations, activity, invade, abuzz, enemy |
| process\_emote · - | — | [L192 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hollowshade/War_Trigger.lua#L192) defensive · variable |
| determine\_race · - | — | parse parse camp |
| attack\_cleanup · - | — | depop\_all v |
| attack\_cleanup · - | — | depop\_all v |
| reset\_zone · - | — | process\_cond process\_cond conditions |
| reset\_zone · - | — | signal v, 100 |
| process\_cond · - | — | spawn\_condition "hollowshade", 0, i, v |

