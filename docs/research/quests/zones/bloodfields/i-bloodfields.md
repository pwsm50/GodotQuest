# bloodfields · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a mindburrow feran](#i00528) · [a reclusive girplan](#i00530) · [a reclusive girplan](#i00531) · [a reclusive girplan](#i00532) · [a reclusive girplan](#i00533) · [a reclusive girplan](#i00534) · [a savage feran](#i00529) · [Barowsar](#i00535) · [Caller Donivin](#i00520) · [Cryssa](#i00536) · [Discordling Dark Animist](#i00521) · [Elite Dragorn Jekisia](#i00522) · [Girplan Slasher](#i00537) · [Keetra the Lost](#i00523) · [Kragsmash](#i00524) · [Lenarsk](#i00538) · [marshall trap](#i00541) · [Myrhee the Flighty](#i00525) · [player](#i00542) · [Rolthee Roundbelly](#i00526) · [script init](#i00543) · [Tarvash Scriller](#i00539) · [The Keeper](#i00540) · [Tormented Scout](#i00527)

## I00528

**a mindburrow feran** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bloodfields/%2523a_mindburrow_feran.lua)

NPC candidates 301071

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 #a\_burnmuzle\_feran · 301072, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## I00530

**a reclusive girplan** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bloodfields/301033.lua)

NPC candidates 301033

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 #a\_reclusive\_girplan · 301073, 0, 0, -1292, 61, -910.61, 0 |
| event\_death\_complete · - | — | [L3 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bloodfields/301033.lua#L3) Attracted, Girplan, commotion, reclusive, emerges, hiding, recent |
| event\_spawn · - | — | set\_timer "despawn", 930 \* 1000 |
| event\_timer · 12 | e.timer == "despawn" | [L14 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bloodfields/301033.lua#L14) reclusive, girplans, caves, slink • depop |
| event\_timer · 15>17 | e.timer=="blur" → hate\_list ~= nil and tonumber(hate\_list) == 1 | CastedSpellFinished 5604, NPC.HateRandom |
| event\_timer · 15>19 | e.timer=="blur" → hate\_list ~= nil and tonumber(hate\_list) == 2 | CastedSpellFinished 5604, NPC.HateRandom • CastedSpellFinished 5604, NPC.HateRandom |
| event\_timer · 15>22 | e.timer=="blur" → hate\_list ~= nil and tonumber(hate\_list) \>= 3 | CastedSpellFinished 5604, NPC.HateRandom • CastedSpellFinished 5604, NPC.HateRandom • CastedSpellFinished 5604, NPC.HateRandom |
| event\_timer · 15 | e.timer=="blur" | [L27 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bloodfields/301033.lua#L27) opponents, several, flings, flying, toward |
| event\_combat · 33 | e.joined | set\_timer "blur", 15\*1000 |
| event\_combat · 35 | otherwise | stop\_timer "blur" |

## I00531

**a reclusive girplan** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bloodfields/301073.lua)

NPC candidates 301073

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 #a\_reclusive\_girplan · 301074, 0, 0, -135, 996, -622.81, 0 |
| event\_death\_complete · - | — | [L3 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bloodfields/301073.lua#L3) Attracted, Girplan, commotion, reclusive, emerges, hiding, recent |
| event\_spawn · - | — | set\_timer "despawn", 930 \* 1000 |
| event\_timer · 12 | e.timer == "despawn" | [L14 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bloodfields/301073.lua#L14) reclusive, girplans, caves, slink • depop |
| event\_timer · 15>17 | e.timer=="blur" → hate\_list ~= nil and tonumber(hate\_list) == 1 | CastedSpellFinished 5604, NPC.HateRandom |
| event\_timer · 15>19 | e.timer=="blur" → hate\_list ~= nil and tonumber(hate\_list) == 2 | CastedSpellFinished 5604, NPC.HateRandom • CastedSpellFinished 5604, NPC.HateRandom |
| event\_timer · 15>22 | e.timer=="blur" → hate\_list ~= nil and tonumber(hate\_list) \>= 3 | CastedSpellFinished 5604, NPC.HateRandom • CastedSpellFinished 5604, NPC.HateRandom • CastedSpellFinished 5604, NPC.HateRandom |
| event\_timer · 15 | e.timer=="blur" | [L27 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bloodfields/301073.lua#L27) opponents, several, flings, flying, toward |
| event\_combat · 33 | e.joined | set\_timer "blur", 15\*1000 |
| event\_combat · 35 | otherwise | stop\_timer "blur" |

## I00532

**a reclusive girplan** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bloodfields/301074.lua)

NPC candidates 301074

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 #a\_reclusive\_girplan · 301075, 0, 0, 940, 106, -938.43, 0 |
| event\_death\_complete · - | — | [L3 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bloodfields/301074.lua#L3) Attracted, Girplan, commotion, reclusive, emerges, hiding, recent |
| event\_spawn · - | — | set\_timer "despawn", 930 \* 1000 |
| event\_timer · 12 | e.timer == "despawn" | [L14 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bloodfields/301074.lua#L14) reclusive, girplans, caves, slink • depop |
| event\_timer · 15>17 | e.timer=="blur" → hate\_list ~= nil and tonumber(hate\_list) == 1 | CastedSpellFinished 5604, NPC.HateRandom |
| event\_timer · 15>19 | e.timer=="blur" → hate\_list ~= nil and tonumber(hate\_list) == 2 | CastedSpellFinished 5604, NPC.HateRandom • CastedSpellFinished 5604, NPC.HateRandom |
| event\_timer · 15>22 | e.timer=="blur" → hate\_list ~= nil and tonumber(hate\_list) \>= 3 | CastedSpellFinished 5604, NPC.HateRandom • CastedSpellFinished 5604, NPC.HateRandom • CastedSpellFinished 5604, NPC.HateRandom |
| event\_timer · 15 | e.timer=="blur" | [L27 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bloodfields/301074.lua#L27) opponents, several, flings, flying, toward |
| event\_combat · 33 | e.joined | set\_timer "blur", 15\*1000 |
| event\_combat · 35 | otherwise | stop\_timer "blur" |

## I00533

**a reclusive girplan** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bloodfields/301075.lua)

NPC candidates 301075

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 #a\_reclusive\_girplan · 301076, 0, 0, -252, 1324, -721.67, 0 |
| event\_death\_complete · - | — | [L3 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bloodfields/301075.lua#L3) Attracted, Girplan, commotion, reclusive, emerges, hiding, recent |
| event\_spawn · - | — | set\_timer "despawn", 930 \* 1000 |
| event\_timer · 12 | e.timer == "despawn" | [L14 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bloodfields/301075.lua#L14) reclusive, girplans, caves, slink • depop |
| event\_timer · 15>17 | e.timer=="blur" → hate\_list ~= nil and tonumber(hate\_list) == 1 | CastedSpellFinished 5604, NPC.HateRandom |
| event\_timer · 15>19 | e.timer=="blur" → hate\_list ~= nil and tonumber(hate\_list) == 2 | CastedSpellFinished 5604, NPC.HateRandom • CastedSpellFinished 5604, NPC.HateRandom |
| event\_timer · 15>22 | e.timer=="blur" → hate\_list ~= nil and tonumber(hate\_list) \>= 3 | CastedSpellFinished 5604, NPC.HateRandom • CastedSpellFinished 5604, NPC.HateRandom • CastedSpellFinished 5604, NPC.HateRandom |
| event\_timer · 15 | e.timer=="blur" | [L27 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bloodfields/301075.lua#L27) opponents, several, flings, flying, toward |
| event\_combat · 33 | e.joined | set\_timer "blur", 15\*1000 |
| event\_combat · 35 | otherwise | stop\_timer "blur" |

## I00534

**a reclusive girplan** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bloodfields/301076.lua)

NPC candidates 301076

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 3 | qglobals\["rog\_bf\_trigger"\] == "1" | spawn2 #Rolthee\_Roundbelly · 301079, 0, 0, -1257, 144, -913, 0 • delete\_global "rog\_bf\_trigger" |
| event\_death\_complete · 6 | otherwise | spawn2 #Myrhee\_the\_Flighty · 301077, 0, 0, -1257, 144, -913, 0 |
| event\_death\_complete · - | — | [L9 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bloodfields/301076.lua#L9) Attracted, Girplan, commotion, reclusive, emerges, hiding, recent |
| event\_spawn · - | — | set\_timer "despawn", 930 \* 1000 |
| event\_timer · 18 | e.timer == "despawn" | [L20 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bloodfields/301076.lua#L20) reclusive, girplans, caves, slink • depop |
| event\_timer · 21>23 | e.timer=="blur" → hate\_list ~= nil and tonumber(hate\_list) == 1 | CastedSpellFinished 5604, NPC.HateRandom |
| event\_timer · 21>25 | e.timer=="blur" → hate\_list ~= nil and tonumber(hate\_list) == 2 | CastedSpellFinished 5604, NPC.HateRandom • CastedSpellFinished 5604, NPC.HateRandom |
| event\_timer · 21>28 | e.timer=="blur" → hate\_list ~= nil and tonumber(hate\_list) \>= 3 | CastedSpellFinished 5604, NPC.HateRandom • CastedSpellFinished 5604, NPC.HateRandom • CastedSpellFinished 5604, NPC.HateRandom |
| event\_timer · 21 | e.timer=="blur" | [L33 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bloodfields/301076.lua#L33) opponents, several, flings, flying, toward |
| event\_combat · 39 | e.joined | set\_timer "blur", 15\*1000 |
| event\_combat · 41 | otherwise | stop\_timer "blur" |

## I00529

**a savage feran** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bloodfields/%2523a_savage_feran.lua)

NPC candidates 301070

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 #a\_mindburrow\_feran · 301071, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## I00535

**Barowsar** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bloodfields/Barowsar.lua)

NPC candidates 301028

**Inputs** · hail / lenarsk / head / arm / wrist / hand / chest / leg / feet

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4>5 | player:GetFaction(NPC) \<= 2 → e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bloodfields/Barowsar.lua#L6) \[Lenarsk\] · Master, Lenarsk, Muramites, Apprentice, Tanner, Barowsar, properly, dragorn, service, deeply, spoken · directions, greeting, question · variable |
| event\_say · 4>7 | player:GetFaction(NPC) \<= 2 → e.message:findi("lenarsk") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bloodfields/Barowsar.lua#L8) \[hands / wrists / arms / head / chest / legs / feet\] · Kuua's, Muramites, Rather, accomplished, wilderness, conscript, kowtowing, strongest · gratitude, question |
| event\_say · 4>9 | player:GetFaction(NPC) \<= 2 → e.message:findi("head") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bloodfields/Barowsar.lua#L10) Discord, Noble, Yemall, Arcane, Although, Muramites, Duskfall, Chronicles, Muramite, Master, Lenarsk's, reflections, collection, tirelessly · request, gratitude |
| event\_say · 4>11 | player:GetFaction(NPC) \<= 2 → e.message:findi("arm") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bloodfields/Barowsar.lua#L12) Kuua, Muramites, Dansk, Old, Discord, Master, Lenarsk's, collection, armguards, mountains, blossoms, hatching · request, directions, gratitude |
| event\_say · 4>13 | player:GetFaction(NPC) \<= 2 → e.message:findi("wrist") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bloodfields/Barowsar.lua#L14) Dranik, Kuua, Among, Dranik's, Muramites, Blood, Standard, Dansk, wristguard, creations, firstborn, artifact, branches · request, gratitude, standing, conflict |
| event\_say · 4>15 | player:GetFaction(NPC) \<= 2 → e.message:findi("hand") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bloodfields/Barowsar.lua#L16) Harbinger's, Spire, Mata, Muram, Dranik's, Scar, Muramite, communication, glistening, masterwork, murkglider, captains · request, gratitude, trade, conflict |
| event\_say · 4>17 | player:GetFaction(NPC) \<= 2 → e.message:findi("chest") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bloodfields/Barowsar.lua#L18) Jelvan, Eldest, Muramites, Dranik, Master, Lenarsk, hatchling, greatest, memories, tattered, tutelage · request, gratitude |
| event\_say · 4>19 | player:GetFaction(NPC) \<= 2 → e.message:findi("leg") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bloodfields/Barowsar.lua#L20) Kuua, Discord, Muramites, Discord-ravaged, Others, Discord's, Regardless, Mata, Muram, Secure, dragorn-crafted, irreverence, destroyed, lingering · request, standing |
| event\_say · 4>21 | player:GetFaction(NPC) \<= 2 → e.message:findi("feet") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bloodfields/Barowsar.lua#L22) Discord, Kuua, Muramites, Muramite, Kuuan, Dragorn, Burying, treacheries, conspired, descended, determine, traitors' · request, hunt, gratitude |
| event\_say · 24 | otherwise | [L25 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bloodfields/Barowsar.lua#L25) hisses |
| event\_trade · 34>36 | player:GetFaction(NPC) \<= 2 or player.GM and (class == "Monk" or class == "Beastlord" or class == "Druid" or player.GM) → ? #51446 + ? #51467 + ? #51467 | [L37 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bloodfields/Barowsar.lua#L37) Hopefully, Muramites, possible, stealing, leather, accept, attack · gratitude, trade, conflict · variable |
| event\_trade · 34>36>38 | player:GetFaction(NPC) \<= 2 or player.GM and (class == "Monk" or class == "Beastlord" or class == "Druid" or player.GM) → ? #51446 + ? #51467 + ? #51467 → class == "Monk" or player.GM | QuestReward ? #70786 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 34>36>41 | player:GetFaction(NPC) \<= 2 or player.GM and (class == "Monk" or class == "Beastlord" or class == "Druid" or player.GM) → ? #51446 + ? #51467 + ? #51467 → class == "Beastlord" or player.GM | QuestReward ? #70842 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 34>36>44 | player:GetFaction(NPC) \<= 2 or player.GM and (class == "Monk" or class == "Beastlord" or class == "Druid" or player.GM) → ? #51446 + ? #51467 + ? #51467 → class == "Druid" or player.GM | QuestReward ? #70779 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 34>49 | player:GetFaction(NPC) \<= 2 or player.GM and (class == "Monk" or class == "Beastlord" or class == "Druid" or player.GM) → ? #51445 + ? #51466 + ? #51466 | [L50 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bloodfields/Barowsar.lua#L50) Blood, Standard, Dranik, Mata, Muram, wristguard, promised, believe, dragorn, existed · request, gratitude, conflict |
| event\_trade · 34>49>51 | player:GetFaction(NPC) \<= 2 or player.GM and (class == "Monk" or class == "Beastlord" or class == "Druid" or player.GM) → ? #51445 + ? #51466 + ? #51466 → class == "Monk" or player.GM | QuestReward ? #70785 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 34>49>54 | player:GetFaction(NPC) \<= 2 or player.GM and (class == "Monk" or class == "Beastlord" or class == "Druid" or player.GM) → ? #51445 + ? #51466 + ? #51466 → class == "Beastlord" or player.GM | QuestReward ? #70841 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 34>49>57 | player:GetFaction(NPC) \<= 2 or player.GM and (class == "Monk" or class == "Beastlord" or class == "Druid" or player.GM) → ? #51445 + ? #51466 + ? #51466 → class == "Druid" or player.GM | QuestReward ? #70778 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 34>60 | player:GetFaction(NPC) \<= 2 or player.GM and (class == "Monk" or class == "Beastlord" or class == "Druid" or player.GM) → ? #51444 + ? #51465 + ? #51465 | [L61 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bloodfields/Barowsar.lua#L61) Kuua, Muramites, armguards, envision, promised, efforts, leather · request, gratitude · variable |
| event\_trade · 34>60>62 | player:GetFaction(NPC) \<= 2 or player.GM and (class == "Monk" or class == "Beastlord" or class == "Druid" or player.GM) → ? #51444 + ? #51465 + ? #51465 → class == "Monk" or player.GM | QuestReward ? #70784 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 34>60>65 | player:GetFaction(NPC) \<= 2 or player.GM and (class == "Monk" or class == "Beastlord" or class == "Druid" or player.GM) → ? #51444 + ? #51465 + ? #51465 → class == "Beastlord" or player.GM | QuestReward ? #70840 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 34>60>68 | player:GetFaction(NPC) \<= 2 or player.GM and (class == "Monk" or class == "Beastlord" or class == "Druid" or player.GM) → ? #51444 + ? #51465 + ? #51465 → class == "Druid" or player.GM | QuestReward ? #70777 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 34>71 | player:GetFaction(NPC) \<= 2 or player.GM and (class == "Monk" or class == "Beastlord" or class == "Druid" or player.GM) → ? #51440 + ? #51461 + ? #51461 | [L72 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bloodfields/Barowsar.lua#L72) Duskfall, Chronicles, contained, extracted, knowledge, forever, leather · request, gratitude |
| event\_trade · 34>71>73 | player:GetFaction(NPC) \<= 2 or player.GM and (class == "Monk" or class == "Beastlord" or class == "Druid" or player.GM) → ? #51440 + ? #51461 + ? #51461 → class == "Monk" or player.GM | QuestReward ? #70783 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 34>71>76 | player:GetFaction(NPC) \<= 2 or player.GM and (class == "Monk" or class == "Beastlord" or class == "Druid" or player.GM) → ? #51440 + ? #51461 + ? #51461 → class == "Beastlord" or player.GM | QuestReward ? #70839 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 34>71>79 | player:GetFaction(NPC) \<= 2 or player.GM and (class == "Monk" or class == "Beastlord" or class == "Druid" or player.GM) → ? #51440 + ? #51461 + ? #51461 → class == "Druid" or player.GM | QuestReward ? #70776 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 34>82 | player:GetFaction(NPC) \<= 2 or player.GM and (class == "Monk" or class == "Beastlord" or class == "Druid" or player.GM) → ? #51441 + ? #51462 + ? #51462 + ? #51462 | [L83 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bloodfields/Barowsar.lua#L83) Yumall, Alas, Muramites, recognize, markings, promised, against, leather |
| event\_trade · 34>82>84 | player:GetFaction(NPC) \<= 2 or player.GM and (class == "Monk" or class == "Beastlord" or class == "Druid" or player.GM) → ? #51441 + ? #51462 + ? #51462 + ? #51462 → class == "Monk" or player.GM | QuestReward ? #70788 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 34>82>87 | player:GetFaction(NPC) \<= 2 or player.GM and (class == "Monk" or class == "Beastlord" or class == "Druid" or player.GM) → ? #51441 + ? #51462 + ? #51462 + ? #51462 → class == "Beastlord" or player.GM | QuestReward ? #70844 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 34>82>90 | player:GetFaction(NPC) \<= 2 or player.GM and (class == "Monk" or class == "Beastlord" or class == "Druid" or player.GM) → ? #51441 + ? #51462 + ? #51462 + ? #51462 → class == "Druid" or player.GM | QuestReward ? #70781 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 34>93 | player:GetFaction(NPC) \<= 2 or player.GM and (class == "Monk" or class == "Beastlord" or class == "Druid" or player.GM) → ? #51442 + ? #51463 + ? #51463 + ? #51463 | [L94 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bloodfields/Barowsar.lua#L94) Muramites, Dranik, Master, Lenarsk, leggings, promised, crafted, reduced, removed · gratitude |
| event\_trade · 34>93>95 | player:GetFaction(NPC) \<= 2 or player.GM and (class == "Monk" or class == "Beastlord" or class == "Druid" or player.GM) → ? #51442 + ? #51463 + ? #51463 + ? #51463 → class == "Monk" or player.GM | QuestReward ? #70789 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 34>93>98 | player:GetFaction(NPC) \<= 2 or player.GM and (class == "Monk" or class == "Beastlord" or class == "Druid" or player.GM) → ? #51442 + ? #51463 + ? #51463 + ? #51463 → class == "Beastlord" or player.GM | QuestReward ? #70845 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 34>93>101 | player:GetFaction(NPC) \<= 2 or player.GM and (class == "Monk" or class == "Beastlord" or class == "Druid" or player.GM) → ? #51442 + ? #51463 + ? #51463 + ? #51463 → class == "Druid" or player.GM | QuestReward ? #70782 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 34>104 | player:GetFaction(NPC) \<= 2 or player.GM and (class == "Monk" or class == "Beastlord" or class == "Druid" or player.GM) → ? #51443 + ? #51464 + ? #51464 | [L105 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bloodfields/Barowsar.lua#L105) Muramites, Kuua, understand, promised, crafted, dragorn, horrors · gratitude · variable |
| event\_trade · 34>104>106 | player:GetFaction(NPC) \<= 2 or player.GM and (class == "Monk" or class == "Beastlord" or class == "Druid" or player.GM) → ? #51443 + ? #51464 + ? #51464 → class == "Monk" or player.GM | QuestReward ? #70787 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 34>104>109 | player:GetFaction(NPC) \<= 2 or player.GM and (class == "Monk" or class == "Beastlord" or class == "Druid" or player.GM) → ? #51443 + ? #51464 + ? #51464 → class == "Beastlord" or player.GM | QuestReward ? #70843 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 34>104>112 | player:GetFaction(NPC) \<= 2 or player.GM and (class == "Monk" or class == "Beastlord" or class == "Druid" or player.GM) → ? #51443 + ? #51464 + ? #51464 → class == "Druid" or player.GM | QuestReward ? #70780 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00520

**Caller Donivin** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bloodfields/%2523Caller_Donivin.lua)

NPC candidates 301024

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bloodfields/%2523Caller_Donivin.lua#L4) Shoo, patronizing, likewise |
| event\_trade · 11 | qglobals\["Fatestealer"\] == "3" and ? #52349 + ? #52350 + ? #52351 + ? #52352 and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(301033) | [L14 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bloodfields/%2523Caller_Donivin.lua#L14) Attracted, Girplan, commotion, reclusive, emerges, hiding, recent • set\_global "rog\_bf\_trigger", "1", 3, "H1" • spawn2 #a\_reclusive\_girplan · 301033, 0, 0, 72, 1749, -895, 70 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00536

**Cryssa** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bloodfields/Cryssa.lua)

NPC candidates 301025

**Inputs** · hail \| cleric20 \| 2

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") and qglobals\["cleric20"\] ~= nil and qglobals\["cleric20"\] \>= "2" | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bloodfields/Cryssa.lua#L7) Nice, Plasmatic, Priesthood, Disciples, Muramites, Discord, Mata, Muram, relinquishing, information, activities, contacting, officially · request, directions, greeting |
| event\_trade · 15>16 | qglobals\["cleric20"\] ~= nil and qglobals\["cleric20"\] \>= "2" → Top Section of an Engraved Signet #9956 + Bottom Section of an Engraved Signet #10399 + Center Section of an Engraved Signet #10235 | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bloodfields/Cryssa.lua#L17) Interesting, illusion, whatever, appears, correct, locate • SummonItem Enchanted Signet of the Disciples #12080 • set\_global "cleric20\_darkdisciples", "1", 5, "F" |
| event\_trade · 15>20 | qglobals\["cleric20"\] ~= nil and qglobals\["cleric20"\] \>= "2" → Dark Red Robe #12433 | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bloodfields/Cryssa.lua#L21) Omat, quickly, can't · request, question • SummonItem Dark Red Robe #12433 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00521

**Discordling Dark Animist** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bloodfields/%2523Discordling_Dark_Animist.lua)

NPC candidates 303094, 336126, 301069

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 1800 \* 1000 |
| event\_spawn · - | — | spawn2 #a\_savage\_feran · 301070, 0, 0, NPC.X+15, NPC.Y, NPC.Z, NPC.Heading |
| event\_spawn · - | — | spawn2 #a\_savage\_feran · 301070, 0, 0, NPC.X-15, NPC.Y, NPC.Z, NPC.Heading |
| event\_spawn · - | — | spawn2 #a\_savage\_feran · 301070, 0, 0, NPC.X, NPC.Y+15, NPC.Z, NPC.Heading |
| event\_spawn · - | — | spawn2 #a\_savage\_feran · 301070, 0, 0, NPC.X, NPC.Y-15, NPC.Z, NPC.Heading |
| event\_spawn · - | — | spawn2 #a\_savage\_feran · 301070, 0, 0, NPC.X-15, NPC.Y+15, NPC.Z, NPC.Heading |
| event\_spawn · - | — | spawn2 #a\_savage\_feran · 301070, 0, 0, NPC.X+15, NPC.Y-15, NPC.Z, NPC.Heading |
| event\_timer · 12 | e.timer=="depop" | stop\_timer "depop" • depop\_all 301070 • depop\_all 301071 • depop\_all 301072 • depop |

## I00522

**Elite Dragorn Jekisia** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bloodfields/%2523Elite_Dragorn_Jekisia.lua)

NPC candidates 301032

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 23 | e.joined and not aggro | set\_next\_hp\_event 95 • set\_timer "Reset", 1200000 |
| event\_timer · 35 | e.timer == "aggro\_one" | stop\_timer 'aggro\_one' • AddToHateList NPC.Target, 1 |
| event\_timer · 42 | e.timer == "aggro\_two" | stop\_timer 'aggro\_two' • AddToHateList NPC.Target, 1 |
| event\_timer · 49 | e.timer == "aggro\_three" | stop\_timer 'aggro\_three' • AddToHateList NPC.Target, 1 |
| event\_timer · 56 | e.timer == "aggro\_four" | stop\_timer 'aggro\_four' • AddToHateList NPC.Target, 1 |
| event\_timer · 64 | e.timer == "aggro\_five" | stop\_timer 'aggro\_five' • AddToHateList NPC.Target, 1 |
| event\_timer · 71 | e.timer == "aggro\_six" | stop\_timer 'aggro\_six' • AddToHateList NPC.Target, 1 |
| event\_timer · 78 | e.timer == "aggro\_seven" | stop\_timer 'aggro\_seven' • AddToHateList NPC.Target, 1 |
| event\_timer · 85 | e.timer == "Reset" | [L91 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bloodfields/%2523Elite_Dragorn_Jekisia.lua#L91) Jekisia, caverns, lackyes, escape, cover, sight · standing • stop\_timer 'Reset' • depop\_all 301080 • depop\_with\_timer |
| event\_hp · 99 | e.hp\_event == 95 | [L103 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bloodfields/%2523Elite_Dragorn_Jekisia.lua#L103) escape • set\_timer "aggro\_one", 5000 • MoveTo -1011.34, 1181.00, -796.67, 374.0, true • AddToHateList NPC.Target, 1 • spawn2 A\_Dragorn\_flunky · 301080, 0, 0, -1011.34, 1181.00, -796.67, 374.0 • AddToHateList NPC.Target, 1 • spawn2 A\_Dragorn\_flunky · 301080, 0, 0, -1185.64, 1188.02, -797.20, 202.5 • set\_next\_hp\_event 80 |
| event\_hp · 113 | e.hp\_event == 80 | [L116 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bloodfields/%2523Elite_Dragorn_Jekisia.lua#L116) escape • set\_timer "aggro\_two", 12000 • MoveTo -741.96, 1500.63, -775.38, 172.8, true • AddToHateList NPC.Target, 1 • spawn2 A\_Dragorn\_flunky · 301080, 0, 0, -818.22, 1337.98, -797.53, 44.3 • AddToHateList NPC.Target, 1 • spawn2 A\_Dragorn\_flunky · 301080, 0, 0, -608.04, 1415.31, -795.92, 433.8 • set\_next\_hp\_event 70 |
| event\_hp · 126 | e.hp\_event == 70 | [L129 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bloodfields/%2523Elite_Dragorn_Jekisia.lua#L129) escape • set\_timer "aggro\_three", 15000 • MoveTo -375.58, 1392.45, -767.52, 379.3, true • AddToHateList NPC.Target, 1 • spawn2 A\_Dragorn\_flunky · 301080, 0, 0, -274.36, 1393.50, -742.61, 377.5 • AddToHateList NPC.Target, 1 • spawn2 A\_Dragorn\_flunky · 301080, 0, 0, -493.40, 1315.91, -775.38, 26.5 • set\_next\_hp\_event 50 |
| event\_hp · 139 | e.hp\_event == 50 | [L142 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bloodfields/%2523Elite_Dragorn_Jekisia.lua#L142) escape • set\_timer "aggro\_four", 15000 • MoveTo -258.53, 1173.08, -689.41, 390.5, true • AddToHateList NPC.Target, 1 • spawn2 A\_Dragorn\_flunky · 301080, 0, 0, -125.30, 1126.13, -659.20, 501.8 • AddToHateList NPC.Target, 1 • spawn2 A\_Dragorn\_flunky · 301080, 0, 0, -294.53, 1312.90, -713.80, 329.5 • set\_next\_hp\_event 30 |
| event\_hp · 152 | e.hp\_event == 30 | [L155 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bloodfields/%2523Elite_Dragorn_Jekisia.lua#L155) escape • set\_timer "aggro\_five", 15000 • MoveTo -134.00, 892.68, -639.63, 3.8, true • AddToHateList NPC.Target, 1 • spawn2 A\_Dragorn\_flunky · 301080, 0, 0, -150.46, 1194.71, -662.03, 197.5 • AddToHateList NPC.Target, 1 • spawn2 A\_Dragorn\_flunky · 301080, 0, 0, -163.99, 656.34, -585.89, 21.5 • set\_next\_hp\_event 20 |
| event\_hp · 165 | e.hp\_event == 20 | [L168 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bloodfields/%2523Elite_Dragorn_Jekisia.lua#L168) escape • set\_timer "aggro\_six", 10000 • MoveTo -178.16, 475.92, -569.78, 506.8, true • AddToHateList NPC.Target, 1 • spawn2 A\_Dragorn\_flunky · 301080, 0, 0, -169.57, 293.36, -611.36, 9.3 • AddToHateList NPC.Target, 1 • spawn2 A\_Dragorn\_flunky · 301080, 0, 0, -132.06, 881.63, -639.63, 268.8 • set\_next\_hp\_event 5 |
| event\_hp · 178 | e.hp\_event == 5 | [L181 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bloodfields/%2523Elite_Dragorn_Jekisia.lua#L181) escape • set\_timer "aggro\_seven", 5000 • MoveTo -164.66, 319.41, -602.64, 509.8, true • AddToHateList NPC.Target, 1 • spawn2 A\_Dragorn\_flunky · 301080, 0, 0, -180.49, 528.32, -568.11, 256.8 • AddToHateList NPC.Target, 1 • spawn2 A\_Dragorn\_flunky · 301080, 0, 0, -167.13, 281.34, -611.35, 5.8 |

## I00537

**Girplan Slasher** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bloodfields/Girplan_Slasher.lua)

NPC candidates 301027

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 3 | not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(301027) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(301063) | unique\_spawn Girplan\_Devourer · 301063, 0, 0, 787, -672, -757, 504 |
| event\_death\_complete · 6 | not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(301027) and eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(301063) | spawn2 Girplan\_Lacerator · 301085, 0, 0, 787, -672, -757, 504 |

## I00523

**Keetra the Lost** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bloodfields/%2523Keetra_the_Lost.lua)

NPC candidates 301078

**Inputs** · lirprin sent me \| Fatestealer \| 3

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("lirprin sent me") and qglobals\["Fatestealer"\] == "3" | [L5 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bloodfields/%2523Keetra_the_Lost.lua#L5) Keetra's, confirmed, innocence • set\_global "rogue\_epic\_keetra", "1", 5, "F" • depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00524

**Kragsmash** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bloodfields/%2523Kragsmash.lua)

NPC candidates 301035

**Inputs** · hail \| monk\_epic \| 7 / insist \| monk\_epic \| 7 / hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | qglobals\["monk\_epic"\] ~= nil and qglobals\["monk\_epic"\] \>= "7" and e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bloodfields/%2523Kragsmash.lua#L4) \[insist\] · provide, undoing, demise, insist, quick · directions · variable • [L4 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bloodfields/%2523Kragsmash.lua#L4) insist |
| event\_say · 5 | qglobals\["monk\_epic"\] ~= nil and qglobals\["monk\_epic"\] \>= "7" and e.message:findi("insist") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bloodfields/%2523Kragsmash.lua#L6) Prepare, fool, meet · conflict • AddToHateList player, 1 |
| event\_say · 12 | e.message:findi("hail") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bloodfields/%2523Kragsmash.lua#L13) face |
| event\_combat · 18 | e.joined | set\_timer "depop", 1800 \* 1000 • set\_next\_hp\_event 75 |
| event\_timer · 25 | e.timer=="depop" | depop\_with\_timer |
| event\_hp · 31 | e.hp\_event == 75 | set\_next\_hp\_event 50 • spawn2 strength\_of\_body · 301038, 0, 0, -1163, -462, -930, 362 • spawn2 speed\_of\_body · 301039, 0, 0, -1163, -485, -930, 362 |
| event\_hp · 35 | e.hp\_event == 50 | set\_next\_hp\_event 25 • spawn2 strength\_of\_body · 301038, 0, 0, -1163, -462, -930, 362 • spawn2 speed\_of\_body · 301039, 0, 0, -1163, -485, -930, 362 |
| event\_hp · 39 | e.hp\_event == 25 | spawn2 strength\_of\_body · 301038, 0, 0, -1163, -462, -930, 362 • spawn2 speed\_of\_body · 301039, 0, 0, -1163, -485, -930, 362 |

## I00538

**Lenarsk** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bloodfields/Lenarsk.lua)

NPC candidates 301029

**Inputs** · hail / path / order / head / arm / wrist / hand / chest / quick thinking / leg / feet

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4>5 | player:GetFaction(NPC) \<= 1 → e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bloodfields/Lenarsk.lua#L6) \[path\] · Though, Lenarsk, Muramites, Fate, most-favored, sympathetic, clamoring, encourage, infected · warning, greeting, standing |
| event\_say · 4>7 | player:GetFaction(NPC) \<= 1 → e.message:findi("path") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bloodfields/Lenarsk.lua#L8) \[orders\] · Muramites, Therefore, proposition, unfulfilled, courageous, apparent, invaders · request |
| event\_say · 4>9 | player:GetFaction(NPC) \<= 1 → e.message:findi("order") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bloodfields/Lenarsk.lua#L10) \[head / arms / wrists / hands / chest / legs / feet\] · one-of-a-kind, customers, handsome, believe, waiting · request, directions |
| event\_say · 4>11 | player:GetFaction(NPC) \<= 1 → e.message:findi("head") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bloodfields/Lenarsk.lua#L12) Alas, Muramites, Patorav's, Muramite, Noble's, March, wonderfully, enchanted, gleefully, causeway, exchange · request, directions |
| event\_say · 4>13 | player:GetFaction(NPC) \<= 1 → e.message:findi("arm") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bloodfields/Lenarsk.lua#L14) Muramites, Muramite, discordling, everything, beautiful, destroyed, creating · request |
| event\_say · 4>15 | player:GetFaction(NPC) \<= 1 → e.message:findi("wrist") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bloodfields/Lenarsk.lua#L16) riftseekers, creatures, addition, appeared, powerful · request, directions |
| event\_say · 4>17 | player:GetFaction(NPC) \<= 1 → e.message:findi("hand") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bloodfields/Lenarsk.lua#L18) Makyah, Fierce, magnificent, suppleness, necessary, artifact, people's · request, hunt, directions, standing |
| event\_say · 4>19 | player:GetFaction(NPC) \<= 1 → e.message:findi("chest") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bloodfields/Lenarsk.lua#L20) \[quick thinking\] · Jayruk, Hunter, Enraged, Jayruk's, celebrated, decimated, sharpness, swiftness, narrowly · standing, conflict |
| event\_say · 4>21 | player:GetFaction(NPC) \<= 1 → e.message:findi("quick thinking") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bloodfields/Lenarsk.lua#L22) Blinded, Jayruk, Hidden, disappeared, bracelets, following, technique, addition · request, directions |
| event\_say · 4>23 | player:GetFaction(NPC) \<= 1 → e.message:findi("leg") | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bloodfields/Lenarsk.lua#L24) Muramites, Muramite, Three, accomplished, discordlings, particularly, destruction, discordling · request, directions |
| event\_say · 4>25 | player:GetFaction(NPC) \<= 1 → e.message:findi("feet") | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bloodfields/Lenarsk.lua#L26) Though, Vrago, Muramites, Proving, Grounds, dispatching, celebrated, protecting, recognized, tirelessly · request, directions |
| event\_say · 28 | otherwise | [L29 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bloodfields/Lenarsk.lua#L29) approach, attack, hisses · conflict |
| event\_trade · 38>40 | player:GetFaction(NPC) \<= 1 or player.GM and (class == "Monk" or class == "Beastlord" or class == "Druid" or player.GM) → ? #51481 + ? #51502 + ? #51502 | [L41 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bloodfields/Lenarsk.lua#L41) Truly, performed, remaining, scarcely, appears, believe · request • AddEXP 100000 |
| event\_trade · 38>40>43 | player:GetFaction(NPC) \<= 1 or player.GM and (class == "Monk" or class == "Beastlord" or class == "Druid" or player.GM) → ? #51481 + ? #51502 + ? #51502 → class == "Monk" or player.GM | QuestReward ? #70898 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 38>40>46 | player:GetFaction(NPC) \<= 1 or player.GM and (class == "Monk" or class == "Beastlord" or class == "Druid" or player.GM) → ? #51481 + ? #51502 + ? #51502 → class == "Beastlord" or player.GM | QuestReward ? #70954 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 38>40>49 | player:GetFaction(NPC) \<= 1 or player.GM and (class == "Monk" or class == "Beastlord" or class == "Druid" or player.GM) → ? #51481 + ? #51502 + ? #51502 → class == "Druid" or player.GM | QuestReward ? #70891 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 38>54 | player:GetFaction(NPC) \<= 1 or player.GM and (class == "Monk" or class == "Beastlord" or class == "Druid" or player.GM) → ? #51480 + ? #51501 + ? #51501 | [L55 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bloodfields/Lenarsk.lua#L55) Jayruk, enchantments, certainly, examining, fancied, leather · gratitude • AddEXP 100000 |
| event\_trade · 38>54>57 | player:GetFaction(NPC) \<= 1 or player.GM and (class == "Monk" or class == "Beastlord" or class == "Druid" or player.GM) → ? #51480 + ? #51501 + ? #51501 → class == "Monk" or player.GM | QuestReward ? #70897 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 38>54>60 | player:GetFaction(NPC) \<= 1 or player.GM and (class == "Monk" or class == "Beastlord" or class == "Druid" or player.GM) → ? #51480 + ? #51501 + ? #51501 → class == "Beastlord" or player.GM | QuestReward ? #70953 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 38>54>63 | player:GetFaction(NPC) \<= 1 or player.GM and (class == "Monk" or class == "Beastlord" or class == "Druid" or player.GM) → ? #51480 + ? #51501 + ? #51501 → class == "Druid" or player.GM | QuestReward ? #70890 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 38>66 | player:GetFaction(NPC) \<= 1 or player.GM and (class == "Monk" or class == "Beastlord" or class == "Druid" or player.GM) → ? #51479 + ? #51500 + ? #51500 | [L67 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bloodfields/Lenarsk.lua#L67) Though, Muramite, enchantments, claimed, collars, knowing, trouble · request, gratitude • AddEXP 100000 |
| event\_trade · 38>66>69 | player:GetFaction(NPC) \<= 1 or player.GM and (class == "Monk" or class == "Beastlord" or class == "Druid" or player.GM) → ? #51479 + ? #51500 + ? #51500 → class == "Monk" or player.GM | QuestReward ? #70896 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 38>66>72 | player:GetFaction(NPC) \<= 1 or player.GM and (class == "Monk" or class == "Beastlord" or class == "Druid" or player.GM) → ? #51479 + ? #51500 + ? #51500 → class == "Beastlord" or player.GM | QuestReward ? #70952 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 38>66>75 | player:GetFaction(NPC) \<= 1 or player.GM and (class == "Monk" or class == "Beastlord" or class == "Druid" or player.GM) → ? #51479 + ? #51500 + ? #51500 → class == "Druid" or player.GM | QuestReward ? #70889 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 38>78 | player:GetFaction(NPC) \<= 1 or player.GM and (class == "Monk" or class == "Beastlord" or class == "Druid" or player.GM) → ? #51475 + ? #51496 + ? #51496 | [L79 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bloodfields/Lenarsk.lua#L79) Still, enchantment, carefully, crackling, straining, energies • AddEXP 100000 |
| event\_trade · 38>78>81 | player:GetFaction(NPC) \<= 1 or player.GM and (class == "Monk" or class == "Beastlord" or class == "Druid" or player.GM) → ? #51475 + ? #51496 + ? #51496 → class == "Monk" or player.GM | QuestReward ? #70895 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 38>78>84 | player:GetFaction(NPC) \<= 1 or player.GM and (class == "Monk" or class == "Beastlord" or class == "Druid" or player.GM) → ? #51475 + ? #51496 + ? #51496 → class == "Beastlord" or player.GM | QuestReward ? #70951 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 38>78>87 | player:GetFaction(NPC) \<= 1 or player.GM and (class == "Monk" or class == "Beastlord" or class == "Druid" or player.GM) → ? #51475 + ? #51496 + ? #51496 → class == "Druid" or player.GM | QuestReward ? #70888 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 38>90 | player:GetFaction(NPC) \<= 1 or player.GM and (class == "Monk" or class == "Beastlord" or class == "Druid" or player.GM) → ? #51476 + ? #51497 + ? #51497 + ? #51497 | [L91 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bloodfields/Lenarsk.lua#L91) Jayruk, Though, attention, certainly, recognize, anywhere, brought · request, trade • AddEXP 100000 |
| event\_trade · 38>90>93 | player:GetFaction(NPC) \<= 1 or player.GM and (class == "Monk" or class == "Beastlord" or class == "Druid" or player.GM) → ? #51476 + ? #51497 + ? #51497 + ? #51497 → class == "Monk" or player.GM | QuestReward ? #70900 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 38>90>96 | player:GetFaction(NPC) \<= 1 or player.GM and (class == "Monk" or class == "Beastlord" or class == "Druid" or player.GM) → ? #51476 + ? #51497 + ? #51497 + ? #51497 → class == "Beastlord" or player.GM | QuestReward ? #70956 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 38>90>99 | player:GetFaction(NPC) \<= 1 or player.GM and (class == "Monk" or class == "Beastlord" or class == "Druid" or player.GM) → ? #51476 + ? #51497 + ? #51497 + ? #51497 → class == "Druid" or player.GM | QuestReward ? #70893 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 38>102 | player:GetFaction(NPC) \<= 1 or player.GM and (class == "Monk" or class == "Beastlord" or class == "Druid" or player.GM) → ? #51477 + ? #51498 + ? #51498 + ? #51498 | [L103 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bloodfields/Lenarsk.lua#L103) commissioned, outstretched, approvingly, customer, dangling · request • AddEXP 100000 |
| event\_trade · 38>102>105 | player:GetFaction(NPC) \<= 1 or player.GM and (class == "Monk" or class == "Beastlord" or class == "Druid" or player.GM) → ? #51477 + ? #51498 + ? #51498 + ? #51498 → class == "Monk" or player.GM | QuestReward ? #70901 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 38>102>108 | player:GetFaction(NPC) \<= 1 or player.GM and (class == "Monk" or class == "Beastlord" or class == "Druid" or player.GM) → ? #51477 + ? #51498 + ? #51498 + ? #51498 → class == "Beastlord" or player.GM | QuestReward ? #70957 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 38>102>111 | player:GetFaction(NPC) \<= 1 or player.GM and (class == "Monk" or class == "Beastlord" or class == "Druid" or player.GM) → ? #51477 + ? #51498 + ? #51498 + ? #51498 → class == "Druid" or player.GM | QuestReward ? #70894 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 38>114 | player:GetFaction(NPC) \<= 1 or player.GM and (class == "Monk" or class == "Beastlord" or class == "Druid" or player.GM) → ? #51478 + ? #51499 + ? #51499 | [L115 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bloodfields/Lenarsk.lua#L115) Muramite, Vrago, tailoring, captured, threaten, pleased, provide · gratitude • AddEXP 100000 |
| event\_trade · 38>114>117 | player:GetFaction(NPC) \<= 1 or player.GM and (class == "Monk" or class == "Beastlord" or class == "Druid" or player.GM) → ? #51478 + ? #51499 + ? #51499 → class == "Monk" or player.GM | QuestReward ? #70899 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 38>114>120 | player:GetFaction(NPC) \<= 1 or player.GM and (class == "Monk" or class == "Beastlord" or class == "Druid" or player.GM) → ? #51478 + ? #51499 + ? #51499 → class == "Beastlord" or player.GM | QuestReward ? #70955 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 38>114>123 | player:GetFaction(NPC) \<= 1 or player.GM and (class == "Monk" or class == "Beastlord" or class == "Druid" or player.GM) → ? #51478 + ? #51499 + ? #51499 → class == "Druid" or player.GM | QuestReward ? #70892 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00541

**marshall trap** · dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bloodfields/marshall_trap.lua)

NPC candidates 301064

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity NPC.X - 100, NPC.X + 100, NPC.Y - 100, NPC.Y + 100 |
| event\_enter · 10 | qglobals\["ranger\_epic"\] == "2" and qglobals\["ranger\_epic\_bloodfield"\] == nil and player:HasItem(62844) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(301065) | [L11 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bloodfields/marshall_trap.lua#L11) Red, Dogwood, Seed, violently, moment, spirit, thrash, earth • set\_global "ranger\_epic\_bloodfield", "1", 2, "H2" • set\_timer "ranger\_epic\_depop", 30\*60\*1000 • load\_encounter 'ranger\_1\_5' • spawn2 #Marshal\_Histent · 301065, 0, 0, 774, 437, -924.8, 394 • spawn2 #Grinbik\_the\_Fertile · 301066, 0, 0, 740, 436, -924.8, 394 • spawn2 #an\_enslaved\_earthmover · 301067, 0, 0, 729, 457, -924.8, 190 • spawn2 #an\_eager\_student · 301068, 0, 0, 762.7, 457, -925.7, 382 • spawn2 #an\_eager\_student · 301068, 0, 0, 762.7, 435, -924.8, 260 |
| event\_timer · 24 | e.timer=="ranger\_epic\_depop" | stop\_timer "ranger\_epic\_depop" • depop\_all 301065 • depop\_all 301066 • depop\_all 301067 • depop\_all 301068 |

## I00525

**Myrhee the Flighty** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bloodfields/%2523Myrhee_the_Flighty.lua)

NPC candidates 301077

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "despawn", 930 \* 1000 |
| event\_timer · 6 | e.timer == "despawn" | [L8 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bloodfields/%2523Myrhee_the_Flighty.lua#L8) reclusive, girplans, caves, slink • depop |
| event\_timer · 9>13 | e.timer=="blur" → client.valid | CastedSpellFinished 5604, client |
| event\_timer · 9 | e.timer=="blur" | [L21 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bloodfields/%2523Myrhee_the_Flighty.lua#L21) opponents, several, flings, flying, toward |
| event\_combat · 27 | e.joined | set\_timer "blur", 15\*1000 |
| event\_combat · 29 | otherwise | stop\_timer "blur" |
| event\_death\_complete · - | — | unique\_spawn #Keetra\_the\_Lost · 301078, 0, 0, -1279, 168, -924, 212 |

## I00542

**player** · quest lead, shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bloodfields/player.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_loot · 2>4 | NPC:Class() == "Warrior" and e.item.ID == 60307 → qglobals\["warrior\_epic"\] ~= nil and qglobals\["warrior\_epic"\] \>= "5" and qglobals\["warr\_epic\_bloodfield"\] == nil | spawn2 a\_chest · 283157, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • set\_global "warr\_epic\_bloodfield", "1", 5, "F" |
| event\_loot · 9>11 | NPC:Class() == "Monk" and e.item.ID == 48137 → qglobals\["monk\_epic"\] ~= nil and qglobals\["monk\_epic"\] \>= "7" and qglobals\["monk\_epic\_bloodfield"\] == nil | spawn2 a\_chest · 283157, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • set\_global "monk\_epic\_bloodfield", "1", 5, "F" |
| event\_loot · 16>18 | NPC:Class() == "Monk" and e.item.ID == 20435 → qglobals\["monk\_epic"\] ~= nil and qglobals\["monk\_epic"\] \>= "8" and qglobals\["monk\_epic\_keeper"\] == nil | spawn2 a\_chest · 283157, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • set\_global "monk\_epic\_keeper", "1", 5, "F" |
| event\_loot · 23>25>26 | NPC:Class() == "Beastlord" and e.item.ID == 57014 → qglobals\["beast\_epic"\] == "20" → qglobals\["bst\_chest\_causeway"\] == nil | spawn2 a\_chest · 893, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • set\_global "bst\_chest\_causeway", "1", 5, "F" |

## I00526

**Rolthee Roundbelly** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bloodfields/%2523Rolthee_Roundbelly.lua)

NPC candidates 301079

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "despawn", 930 \* 1000 |
| event\_timer · 6 | e.timer == "despawn" | [L8 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bloodfields/%2523Rolthee_Roundbelly.lua#L8) reclusive, girplans, caves, slink • depop |
| event\_timer · 9>13 | e.timer=="blur" → client.valid | CastedSpellFinished 5604, client |
| event\_timer · 9 | e.timer=="blur" | [L21 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bloodfields/%2523Rolthee_Roundbelly.lua#L21) opponents, several, flings, flying, toward |
| event\_combat · 27 | e.joined | set\_timer "blur", 15\*1000 |
| event\_combat · 29 | otherwise | stop\_timer "blur" |
| event\_death\_complete · - | — | unique\_spawn #Keetra\_the\_Lost · 301078, 0, 0, -1279, 168, -924, 212 |

## I00543

**script init** · shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bloodfields/script_init.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | load\_encounter 'gaz' |
| file · - | — | load\_encounter 'war' |

## I00539

**Tarvash Scriller** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bloodfields/Tarvash_Scriller.lua)

NPC candidates 301036

**Inputs** · hail / information

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3>4 | qglobals\["berserk\_epic"\] == "9" → e.message:findi("hail") | [L5 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bloodfields/Tarvash_Scriller.lua#L5) Clearly, Ach, Dinnah, business', presence, control, diamond, forming · question |
| event\_say · 3>6 | qglobals\["berserk\_epic"\] == "9" → e.message:findi("information") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bloodfields/Tarvash_Scriller.lua#L7) Information, Ach, 50, anyone, happy, local, since, world · trade, question |
| event\_say · 9 | otherwise | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bloodfields/Tarvash_Scriller.lua#L10) berserker, afraid, follow, arts, seem |
| event\_trade · 17 | qglobals\["berserk\_epic"\] == "9" and platinum 50 | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bloodfields/Tarvash_Scriller.lua#L18) Nothing, Seek, Gnomes, causeway, ancient, company, sumpth', beasts · directions, gratitude, trade |
| event\_trade · 19 | qglobals\["berserk\_epic"\] == "9" and gold 50 | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bloodfields/Tarvash_Scriller.lua#L20) Facetted, Moonstone, Fer, 50, enchantments, persuaded, a'plenty, platinum, already · directions, trade |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00540

**The Keeper** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bloodfields/The_Keeper.lua)

NPC candidates 301030

**Inputs** · hail \| monk\_epic \| 8 / die \| monk\_epic \| 8 / hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | qglobals\["monk\_epic"\] ~= nil and qglobals\["monk\_epic"\] \>= "8" and e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bloodfields/The_Keeper.lua#L4) \[die\] · Order, Rallos, Zek, capabilites, everlasting, newfound, powerful, provided · hunt, conflict · variable • [L4 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bloodfields/The_Keeper.lua#L4) conflict |
| event\_say · 5 | qglobals\["monk\_epic"\] ~= nil and qglobals\["monk\_epic"\] \>= "8" and e.message:findi("die") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bloodfields/The_Keeper.lua#L6) Kaiaren, challenge, discord, forever, useless, within • AddToHateList player, 1 |
| event\_say · 12 | e.message:findi("hail") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bloodfields/The_Keeper.lua#L13) breath · standing, conflict |
| event\_combat · 18 | e.joined | set\_timer "depop", 1800 \* 1000 • set\_next\_hp\_event 65 |
| event\_hp · 25 | e.hp\_event == 65 | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bloodfields/The_Keeper.lua#L26) obey, show, soul • set\_next\_hp\_event 35 |
| event\_hp · 28 | e.hp\_event == 35 | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bloodfields/The_Keeper.lua#L29) forever, cringe, spirit, sound, voice |
| event\_timer · 34 | e.timer=="depop" | depop\_with\_timer |

## I00527

**Tormented Scout** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bloodfields/%2523Tormented_Scout.lua)

NPC candidates 301037

**Inputs** · hail \| beast\_epic \| 20 / strong \| beast\_epic \| 20

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") and qglobals\["beast\_epic"\] == "20" | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bloodfields/%2523Tormented_Scout.lua#L5) \[strong\] · Dis, control, coming, strong, can't, trick · variable • [L5 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bloodfields/%2523Tormented_Scout.lua#L5) strong |
| event\_say · 6 | e.message:findi("strong") and qglobals\["beast\_epic"\] == "20" and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(301069) | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bloodfields/%2523Tormented_Scout.lua#L8) irntrpl, unknown, tongue, xannet, scspy • spawn2 #Discordling\_Dark\_Animist · 301069, 0, 0, 158, -321.4, -756.6, 352 |
| event\_trade · 15 | ? #57014 | [L17 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bloodfields/%2523Tormented_Scout.lua#L17) Wand, Jillaa, Muada, terrible, quickly, looks, power, sorry • SummonItem ? #57052 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

