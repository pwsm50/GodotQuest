# Dragon Necropolis · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[](#i04010) · [123105](#i04007) · [a Chetari warrior](#i04014) · [a ghostly presence](#i04000) · [a nest](#i04015) · [a phase spider](#i04009) · [a pile of bones](#i04016) · [a swarming beetle](#i04017) · [a voracious hatchling](#i04018) · [an amorphous mass](#i04002) · [an amorphous mass](#i04003) · [an amorphous mass](#i04004) · [an amorphous mass](#i04005) · [an amorphous mass](#i04006) · [an Odd Looking Spider](#i04001) · [an out of phase spider](#i04019) · [Excavator Quellin](#i03992) · [Garzicor-s Corpse](#i03993) · [Garzicor-s Wraith](#i03994) · [Hsagra-s Shade](#i03995) · [Jaled Dar-s shade](#i04011) · [Neb](#i04012) · [player](#i04020) · [Queen Raltaas](#i03996) · [script init](#i04021) · [Spirit of Garzicor](#i03997) · [Spirit of Garzicor](#i03998) · [Stiggles Cogswin](#i03999) · [Vesthon Marijakin](#i04008) · [Zlandicar](#i04013)

## I04010

**** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/necropolis/123192.lua)

NPC candidates 123192

**Inputs** · hail / Remember, Garzicor / you are one but two

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "proxsay", 2000 |
| event\_proximity\_say · 16 | e.message:findi("hail") and player.GM | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/necropolis/123192.lua#L17) variable |
| event\_proximity\_say · 19 | e.message:findi("Remember, Garzicor") | set\_timer "pause", 60000 |
| event\_proximity\_say · 22 | e.message:findi("you are one but two") | unique\_spawn #a\_ghostly\_presence · 123193, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 • depop\_with\_timer |
| event\_timer · 29 | e.timer == "pause" | stop\_timer "pause" • set\_timer "help", 6000 |
| event\_timer · 33 | e.timer == "proxsay" | set\_proximity NPC.X-30, NPC.X+30, NPC.Y-30, NPC.Y+30, -999999, 999999, true • stop\_timer "proxsay" |
| event\_timer · 40>42 | e.timer == "help" → musthelp == 1 | [L43 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/necropolis/123192.lua#L43) See source |
| event\_timer · 40>44 | e.timer == "help" → musthelp == 2 | [L45 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/necropolis/123192.lua#L45) home |
| event\_timer · 40>46 | e.timer == "help" → musthelp == 3 | [L47 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/necropolis/123192.lua#L47) vengeance |
| event\_timer · 40>48 | e.timer == "help" → musthelp == 4 | [L49 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/necropolis/123192.lua#L49) Veeshan, awaits |
| event\_timer · 40>50 | e.timer == "help" → musthelp == 5 | [L51 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/necropolis/123192.lua#L51) Kromzek, made · trade |
| event\_timer · 40>52 | e.timer == "help" → musthelp == 6 | [L53 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/necropolis/123192.lua#L53) tired |
| event\_timer · 40>54 | e.timer == "help" → musthelp == 7 | [L55 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/necropolis/123192.lua#L55) Time |
| event\_timer · 40>56 | e.timer == "help" → musthelp == 8 | [L57 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/necropolis/123192.lua#L57) Blood, shed · conflict |
| event\_timer · 40>58 | e.timer == "help" → musthelp == 9 | [L59 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/necropolis/123192.lua#L59) Home |
| event\_timer · 40>60 | e.timer == "help" → musthelp == 10 | [L61 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/necropolis/123192.lua#L61) Vengeance |
| event\_timer · 40>62 | e.timer == "help" → musthelp == 11 | [L63 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/necropolis/123192.lua#L63) Home |
| event\_timer · 40>64 | e.timer == "help" → musthelp == 12 | [L65 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/necropolis/123192.lua#L65) Vengeance |
| event\_timer · 40>66 | e.timer == "help" → musthelp == 13 | [L67 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/necropolis/123192.lua#L67) See source |
| event\_timer · 40>68 | e.timer == "help" → musthelp == 14 | [L70 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/necropolis/123192.lua#L70) sorry • stop\_timer "help" • depop\_with\_timer |

## I04007

**123105** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/necropolis/123105.lua)

Empty file. No dialogue inferred.

## I04014

**a Chetari warrior** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/necropolis/a_Chetari_warrior.lua)

NPC candidates 123009, 123066, 123101, 123095, 123094, 123031

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_killed\_merit · 4>5>8 | player:IsTaskActive(5790) → math.random(100) \<= 30 → otherwise | [L9 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/necropolis/a_Chetari_warrior.lua#L9) impression, pattern, perfect, search, bags · directions |

## I04000

**a ghostly presence** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/necropolis/%2523a_ghostly_presence.lua)

NPC candidates 123193

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 60000 |
| event\_trade · 9 | Vial of Kromzek blood #2063 | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/necropolis/%2523a_ghostly_presence.lua#L10) Graaahhhh, immediately, animation, discarded, spattered, suspended · conflict • spawn2 #Garzicor\`s\_Corpse · 123194, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 • depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_timer · 18 | e.timer == "depop" | stop\_timer "depop" • depop |

## I04015

**a nest** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/necropolis/a_nest.lua)

NPC candidates 123148

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_aggro · - | — | spawn2 a\_swarming\_beetle · 123132, 0, 0, x, y, z, h |
| event\_aggro · - | — | spawn2 a\_swarming\_beetle · 123132, 0, 0, x - 2, y, z, h |
| event\_aggro · - | — | spawn2 a\_swarming\_beetle · 123132, 0, 0, x + 2, y, z, h |
| event\_aggro · - | — | spawn2 a\_swarming\_beetle · 123132, 0, 0, x, y - 2, z, h |
| event\_aggro · - | — | spawn2 a\_swarming\_beetle · 123132, 0, 0, x, y + 2, z, h |
| event\_aggro · - | — | spawn2 a\_swarming\_beetle · 123132, 0, 0, x + 1, y + 1, z, h |
| event\_aggro · - | — | depop\_with\_timer |

## I04009

**a phase spider** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/necropolis/123190.lua)

NPC candidates 123190

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'Depop', 1800 \* 1000 |
| event\_combat · 6 | e.joined | stop\_timer 'Depop' |
| event\_combat · 8 | otherwise | set\_timer 'Depop', 1800 \* 1000 |
| event\_timer · 14 | e.timer == 'Depop' | depop |

## I04016

**a pile of bones** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/necropolis/a_pile_of_bones.lua)

NPC candidates 123162

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · - | — | depop\_with\_timer |
| event\_combat · - | — | spawn2 #a\_dragon\_construct · 123097, 0, 0, x, y, z, h |

## I04017

**a swarming beetle** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/necropolis/a_swarming_beetle.lua)

NPC candidates 123132

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'Depop', 120 \* 1000 |
| event\_combat · 6 | e.joined | stop\_timer 'Depop' |
| event\_combat · 8 | otherwise | set\_timer 'Depop', 120 \* 1000 |
| event\_timer · 14 | e.timer == 'Depop' | depop |

## I04018

**a voracious hatchling** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/necropolis/a_voracious_hatchling.lua)

NPC candidates 123002, 123001, 123089, 123003, 123000

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'Depop', 120 \* 1000 |
| event\_combat · 7 | e.joined | stop\_timer 'Depop' |
| event\_combat · 9 | otherwise | set\_timer 'Depop', 120 \* 1000 |
| event\_timer · 15 | e.timer == 'Depop' | depop |

## I04002

**an amorphous mass** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/necropolis/123019.lua)

NPC candidates 123019

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 3 | which == 1 | spawn2 an\_amorphous\_mass · 123021, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_death\_complete · 5 | which == 2 | spawn2 an\_amorphous\_mass · 123021, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • spawn2 an\_amorphous\_mass · 123021, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## I04003

**an amorphous mass** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/necropolis/123032.lua)

NPC candidates 123032

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 3 | which == 1 | spawn2 an\_amorphous\_mass · 123021, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_death\_complete · 5 | which == 2 | spawn2 an\_amorphous\_mass · 123021, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • spawn2 an\_amorphous\_mass · 123021, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## I04004

**an amorphous mass** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/necropolis/123033.lua)

NPC candidates 123033

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 3 | which == 1 | spawn2 an\_amorphous\_mass · 123021, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_death\_complete · 5 | which == 2 | spawn2 an\_amorphous\_mass · 123021, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • spawn2 an\_amorphous\_mass · 123021, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## I04005

**an amorphous mass** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/necropolis/123034.lua)

NPC candidates 123034

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 3 | which == 1 | spawn2 an\_amorphous\_mass · 123021, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_death\_complete · 5 | which == 2 | spawn2 an\_amorphous\_mass · 123021, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • spawn2 an\_amorphous\_mass · 123021, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## I04006

**an amorphous mass** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/necropolis/123088.lua)

NPC candidates 123088

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 3 | which == 1 | spawn2 an\_amorphous\_mass · 123021, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_death\_complete · 5 | which == 2 | spawn2 an\_amorphous\_mass · 123021, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • spawn2 an\_amorphous\_mass · 123021, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## I04001

**an Odd Looking Spider** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/necropolis/%2523an_Odd_Looking_Spider.lua)

Empty file. No dialogue inferred.

## I04019

**an out of phase spider** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/necropolis/an_out_of_phase_spider.lua)

NPC candidates 123119

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/necropolis/an_out_of_phase_spider.lua#L3) phases • spawn2 a\_phase\_spider · 123190, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |

## I03992

**Excavator Quellin** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/necropolis/%2523Excavator_Quellin.lua)

NPC candidates 123166

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 #Tarn\_Macklin · 123164, 0, 0, -531, 1514, 9, 86 |
| event\_death\_complete · - | — | spawn2 a\_mercenary\_excavator · 123159, 0, 0, -559, 1510, 9, 4 |
| event\_death\_complete · - | — | spawn2 a\_mercenary\_excavator · 123159, 0, 0, -546, 1544, 9, 436 |
| event\_death\_complete · - | — | spawn2 a\_mercenary\_excavator · 123159, 0, 0, -517, 1550, 9, 482 |
| event\_death\_complete · - | — | spawn2 a\_mercenary\_guard · 123165, 0, 0, -580, 1417, 7, 390 |
| event\_death\_complete · - | — | spawn2 a\_mercenary\_guard · 123165, 0, 0, -553, 1452, 6, 250 |
| event\_death\_complete · - | — | spawn2 a\_mercenary\_guard · 123165, 0, 0, -503, 1463, 2, 150 |

## I03993

**Garzicor-s Corpse** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/necropolis/%2523Garzicor-s_Corpse.lua)

NPC candidates 123194

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | attack player.Name |
| event\_death\_complete · - | — | spawn2 #Garzicor\`s\_Wraith · 123195, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## I03994

**Garzicor-s Wraith** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/necropolis/%2523Garzicor-s_Wraith.lua)

NPC candidates 123195

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | attack player.Name |
| event\_death\_complete · - | — | spawn2 #Spirit\_of\_Garzicor · 123196, 0, 0, 983, 1518, -124, 0 |
| event\_death\_complete · - | — | spawn2 #Spirit\_of\_Garzicor\_ · 123197, 0, 0, 1045, 1433, -106, 0 |

## I03995

**Hsagra-s Shade** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/necropolis/%2523Hsagra-s_Shade.lua)

NPC candidates 123172

**Inputs** · hail \| bard15 \| 2

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 19 | qglobals\["bard15"\] == "2" and e.message:findi("hail") | [L20 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/necropolis/%2523Hsagra-s_Shade.lua#L20) Her's, Though, existence, gathering, gratitude, necessary, eternal · request, gratitude, greeting · variable |
| event\_trade · 27>29 | qglobals\["bard15"\] == "2" → ? #77608 + ? #77609 + ? #77610 + ? #77611 | [L31 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/necropolis/%2523Hsagra-s_Shade.lua#L31) Hsagra, necropolis, enveloped, outline, towards, begins • [L32 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/necropolis/%2523Hsagra-s_Shade.lua#L32) Suddenly, necropolis, calcified, realities, complete, draconic • [L33 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/necropolis/%2523Hsagra-s_Shade.lua#L33) lingering, drifting, opening, slither, towards • [L46 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/necropolis/%2523Hsagra-s_Shade.lua#L46) dripping, shambles, forward, flesh • QuestReward none · XP 1 · coin 0c 0s 0g 0p • spawn2 #Vesthon\_Marijakin · 123167, 0, 0, -2653, -222, 12, 310 • spawn2 a\_mercenary\_guard · 123168, 0, 0, -2494, -5, 12, 370 • spawn2 a\_mercenary\_guard · 123168, 0, 0, -2448, -30, 12, 381 • spawn2 a\_mercenary\_guard · 123168, 0, 0, -2469, -3, 12, 382 • spawn2 a\_mercenary\_guard · 123168, 0, 0, -2510, -19, 12, 383 • spawn2 a\_Marijakin\_acolyte · 123169, 0, 0, -2485, -35, 12, 383 • spawn2 a\_Marijakin\_acolyte · 123169, 0, 0, -2462, -19, 12, 383 • spawn2 a\_Marijakin\_acolyte · 123169, 0, 0, -2443, -7, 12, 383 • spawn2 a\_lumbering\_zombie · 123170, 0, 0, -2639, -214, 12, 310 • spawn2 a\_lumbering\_zombie · 123170, 0, 0, -2638, -225, 12, 310 • spawn2 a\_lumbering\_zombie · 123170, 0, 0, -2639, -233, 12, 310 • set\_global "hsagra\_cooldown", "1", 0, "m20" • depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04011

**Jaled Dar-s shade** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/necropolis/Jaled_Dar-s_shade.lua)

NPC candidates 123011

**Inputs** · hail / aid you / the sleeper / task / talismans

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/necropolis/Jaled_Dar-s_shade.lua#L7) Mortal, revenge, rest |
| event\_say · 8 | e.message:findi("aid you") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/necropolis/Jaled_Dar-s_shade.lua#L9) Sleeper, Norrath, salvation, jealousy, terrible, clearly, mistake |
| event\_say · 10 | e.message:findi("the sleeper") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/necropolis/Jaled_Dar-s_shade.lua#L11) Kerafyrm, accomplish, imprisoned, timeless, release, slumber |
| event\_say · 12 | e.message:findi("task") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/necropolis/Jaled_Dar-s_shade.lua#L13) First, Brood, Priceless, Sleeper, participated, talismans, treasures, ceremony, invested |
| event\_say · 14 | e.message:findi("talismans") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/necropolis/Jaled_Dar-s_shade.lua#L15) Sontalak, Lendiniara, Klandicar, Yelinak, Zlandicar, talismans, involved, talisman, sealing, unlock · request |
| event\_trade · 28 | accepted | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/necropolis/Jaled_Dar-s_shade.lua#L29) Seek, Eastern, Wastes, Veeshan's, Peak, Haha, different, entered, domain, dragon, statue · directions, gratitude, question • QuestReward Sleeper's Key #27265 · XP 500000 · coin 0c 0s 0g 0p • set\_zone\_flag 128 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04012

**Neb** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/necropolis/Neb.lua)

NPC candidates 123045

**Inputs** · hail / paebala / chetari / goo / vaniki / zlandicar / help

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 11 | e.message:findi("hail") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/necropolis/Neb.lua#L12) Chika, Paebala, Neb'ri, Neb, Aknila, Start, Nish, Chetari, Avoid, trouble, valkuta, kill, skas, vena · hunt |
| event\_say · 13 | e.message:findi("paebala") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/necropolis/Neb.lua#L14) Ika, Paebala, Toku, Whana, Chetari, chelaki, nealopa, breeds, ratmen, valato |
| event\_say · 15 | e.message:findi("chetari") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/necropolis/Neb.lua#L16) Rika, Chetari, Zlandicar, Asila, Paebala, Canti, Mishi, Villi, Wilta, powerful, revolted, sharpest, bidding, enslave · conflict |
| event\_say · 17 | e.message:findi("goo") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/necropolis/Neb.lua#L18) Unana, Paebala, Chetari, Moaka, Slani, Ogoo, Isak, Makari, Yiyiyiyieh, Neb'ta, Hahaha, Neb, everything, volunteer · gratitude, question |
| event\_say · 19 | e.message:findi("vaniki") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/necropolis/Neb.lua#L20) Vaniki, Bantaka, Zlandicar, Paebala, Vasu, Chetari, approach, boredom, morka, witch, born · conflict |
| event\_say · 21 | e.message:findi("zlandicar") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/necropolis/Neb.lua#L22) Ika, Zlandicar, Maka, Veeshan, Ifa, drikinava, drikinavi, children, dragons, outcast |
| event\_say · 23 | e.message:findi("help") | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/necropolis/Neb.lua#L24) Aakaka, Vala, Vaniki, Zlandicar, Moaka, Neb'ri, Paebala, Neb, rejoice, mitika, reward, strong, vanava · hunt, gratitude |
| event\_trade · 30 | Vaniki's Heart #26033 + Zlandicar's Heart #26009 | [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/necropolis/Neb.lua#L31) Ika, Paebala, Neb, Misu, Vaniki, Zlandicar, Chetari, Mika, Neb's, fighting, conquer, joyful, skasha, skashi · request, conflict • SummonItem Neb's Warbone #26040 • SummonItem Jaled Dar's Tomb Key #28060 • Faction Paebala #463 100 • Faction Chetari #462 -10 • Faction Zlandicar #464 -10 • QuestReward none · XP 250000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04020

**player** · quest lead, shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/necropolis/player.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_loot · 5>7 | NPC.Class == Class.BARD and e.item.ID == 77613 → qglobals\["bard15"\] ~= nil and qglobals\["bard15"\] \>= "3" and qglobals\["bard15\_dracchest"\] == nil | spawn2 a\_chest · 283157, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • set\_global "bard15\_dracchest", "1", 5, "F" |
| event\_enter\_zone · 19>21 | NPC.Class == Class.BARD → qglobals\["hsagra\_cooldown"\] == nil and qglobals\["bard15"\] == "2" | unique\_spawn #Hsagra\`s\_Shade · 123172, 0, 0, -2716, -293, 12, 82 |
| event\_enter\_zone · 19>26>29 | NPC.Class == Class.BARD → qglobals\["drac\_cooldown"\] == nil and qglobals\["bard15"\] ~= nil and qglobals\["bard15"\] \>= "3" and not NPC:HasItem(77613) and not NPC:HasItem(77640) → not entity\_list:IsMobSpawnedByNpcTypeID(123173) and not entity\_list:IsMobSpawnedByNpcTypeID(123174) | unique\_spawn #Vesthon\_Marijakin · 123173, 0, 0, -1050, 1388, 13, 510 |

## I03996

**Queen Raltaas** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/necropolis/%2523Queen_Raltaas.lua)

NPC candidates 123154

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 3 | which == 1 | spawn2 a\_voracious\_hatchling · 123001, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • spawn2 a\_voracious\_hatchling · 123001, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • spawn2 a\_voracious\_hatchling · 123001, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • spawn2 a\_voracious\_hatchling · 123001, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • spawn2 a\_voracious\_hatchling · 123001, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_death\_complete · 9 | which == 2 | spawn2 a\_voracious\_hatchling · 123001, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • spawn2 a\_voracious\_hatchling · 123001, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • spawn2 a\_voracious\_hatchling · 123001, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • spawn2 a\_voracious\_hatchling · 123001, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • spawn2 a\_voracious\_hatchling · 123001, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • spawn2 a\_voracious\_hatchling · 123001, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • spawn2 a\_voracious\_hatchling · 123001, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## I04021

**script init** · shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/necropolis/script_init.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | load\_encounter "vesthon" |

## I03997

**Spirit of Garzicor** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/necropolis/%2523Spirit_of_Garzicor.lua)

NPC candidates 123196

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 900000 |
| event\_trade · 9 | Flawless Diamond #25814 | [L10 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/necropolis/%2523Spirit_of_Garzicor.lua#L10) Slowly, Soon, desperately, fanaticism, whirlpool, flawless, remnants • QuestReward Blackened Diamond #2090 · XP 5000 · coin 0c 0s 0g 0p • depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_timer · 18 | e.timer == "depop" | stop\_timer "depop" • depop |

## I03998

**Spirit of Garzicor** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/necropolis/%2523Spirit_of_Garzicor_.lua)

NPC candidates 123197

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 900000 |
| event\_trade · 9 | Flawless Diamond #25814 | [L10 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/necropolis/%2523Spirit_of_Garzicor_.lua#L10) clutches, vanishes, ghostly, nothing, quickly · standing • QuestReward Gold Tinted Diamond #2091 · XP 5000 · coin 0c 0s 0g 0p • depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_timer · 18 | e.timer == "depop" | stop\_timer "depop" • depop |

## I03999

**Stiggles Cogswin** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/necropolis/%2523Stiggles_Cogswin.lua)

Empty file. No dialogue inferred.

## I04008

**Vesthon Marijakin** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/necropolis/123167.lua)

NPC candidates 123167

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "despawn", 180000 |
| event\_spawn · - | — | set\_timer "emote1", 9000 |
| event\_spawn · - | — | set\_timer "emote2", 20000 |
| event\_spawn · - | — | set\_next\_hp\_event 20 |
| event\_hp · - | — | [L14 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/necropolis/123167.lua#L14) Vesthon, desperation, drifting, staggers, motions, ground |
| event\_hp · - | — | [L15 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/necropolis/123167.lua#L15) Hsagra's, tendrils, quietly, retreat, shadows, benign |
| event\_hp · - | — | spawn2 #Vesthon\`s\_Draconic\_Abomination · 123171, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_hp · - | — | depop |
| event\_timer · 21 | e.timer == "despawn" | depop |
| event\_timer · 23 | e.timer == "emote1" | [L25 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/necropolis/123167.lua#L25) maintaining, impossibly, dripping, ethereal, slithers • [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/necropolis/123167.lua#L26) Hsagra, siphoning, actually, believe, control, chance · gratitude • stop\_timer "emote1" |
| event\_timer · 27 | e.timer == "emote2" | [L29 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/necropolis/123167.lua#L29) Hsagra's, Vesthon, incantation, ethereal, tendrils, appears, echoing • [L30 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/necropolis/123167.lua#L30) Hsagra's, Several, Vesthon, mercenaries, charging, snapping, tendrils, entered • stop\_timer "emote2" |

## I04013

**Zlandicar** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/necropolis/Zlandicar.lua)

NPC candidates 123115

**Inputs** · hail / Jaled Dar / key / task

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3>4 | player:GetFaction(NPC) \<= 5 → e.message:findi("hail") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/necropolis/Zlandicar.lua#L5) Hmm, defenses, watching, further, thought, future · directions, question |
| event\_say · 3>6 | player:GetFaction(NPC) \<= 5 → e.message:findi("Jaled Dar") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/necropolis/Zlandicar.lua#L7) Jaled, Dar, incessant, disturbs, yourself, arrange, dragons · standing |
| event\_say · 3>8 | player:GetFaction(NPC) \<= 5 → e.message:findi("key") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/necropolis/Zlandicar.lua#L9) Nothing, Jaled, Dar, willing, barred, become, realm, talk · question |
| event\_say · 3>10 | player:GetFaction(NPC) \<= 5 → e.message:findi("task") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/necropolis/Zlandicar.lua#L11) Chetari, Paebala, Neb, Necropolis, Neb's, Jaled, Dar's, assaulting, difficulty, preventing, affecting, followers · request |
| event\_trade · 18>19 | player:GetFaction(NPC) \<= 5 → Neb's head #26010 | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/necropolis/Zlandicar.lua#L20) Excellent, Jaled, Dar, prattling, bother, leave, fool, work · standing, conflict • SummonItem Jaled Dar's Tomb Key #28060 • Faction Chetari #462 50 • Faction Zlandicar #464 500 • Faction Claws of Veeshan #430 -50 • Faction Ring of Scale #304 -50 • AddEXP 250000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

