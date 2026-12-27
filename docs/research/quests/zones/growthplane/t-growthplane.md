# Plane of Growth · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a gleaming sphere of light](#t01540) · [a guardian power](#t01541) · [a mosscovered treant](#t01542) · [a mumbling totem man](#t01543) · [a protector of growth](#t01544) · [a reverent treant](#t01545) · [a thifling orator](#t01546) · [a thifling sprite](#t01530) · [Ail the Elder](#t01531) · [Ancient Totem](#t01532) · [Fayl Everstrong](#t01533) · [Guardian of Takish](#t01534) · [keeper of the glades](#t01548) · [Prince Thirneg](#t01535) · [Rumbleroot](#t01536) · [script init](#t01549) · [Treah Greenroot](#t01537) · [Tunare](#t01547) · [Tunarean Earthmelder](#t01538) · [Undogo Digolo](#t01539)

## T01540

**a gleaming sphere of light** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/growthplane/a_gleaming_sphere_of_light.lua)

NPC candidates 127034

**Inputs** · hail / evil / outcast / abilities / tomes / code / language

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | player.Level \>= 55 → e.message:findi("hail") | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/growthplane/a_gleaming_sphere_of_light.lua#L4) Recently, demeanour, another, brother, rending, spirits · variable |
| event\_say · 2>5 | player.Level \>= 55 → e.message:findi("evil") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/growthplane/a_gleaming_sphere_of_light.lua#L6) Somewhere, phantasmists, thoughts, harvest, horrors, masters |
| event\_say · 2>7 | player.Level \>= 55 → e.message:findi("outcast") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/growthplane/a_gleaming_sphere_of_light.lua#L8) mindbending, abilities, knowledge, outcasts, believe |
| event\_say · 2>9 | player.Level \>= 55 → e.message:findi("abilities") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/growthplane/a_gleaming_sphere_of_light.lua#L10) weaknesses, beguilers, ancient, capable, stopped · directions, conflict |
| event\_say · 2>11 | player.Level \>= 55 → e.message:findi("tomes") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/growthplane/a_gleaming_sphere_of_light.lua#L12) Legend, understand, possessed, believed, stumbled, yourself |
| event\_say · 2>13 | player.Level \>= 55 → e.message:findi("code") | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/growthplane/a_gleaming_sphere_of_light.lua#L14) abilities, described, language, powerful, ancient |
| event\_say · 2>15 | player.Level \>= 55 → e.message:findi("language") | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/growthplane/a_gleaming_sphere_of_light.lua#L16) distinctly, understood, abilities, recovered, altering |
| event\_trade · 24 | First Half of Vin\`Pekir's Tome #31445 + Second Half of Vin\`Pekir's Tome #31446 + First Half of Al\`Tarlkal's Tome #31443 + Second Half of Al\`Tarlkal's Tome #31444 and player.Level \>= 55 | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/growthplane/a_gleaming_sphere_of_light.lua#L25) gratitude, teachings, reminder, against, control · gratitude • QuestReward Wreath of Nature #1325 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01541

**a guardian power** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/growthplane/a_guardian_power.lua)

NPC candidates 127037

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_waypoint\_arrive · 2 | e.wp == 2 | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/growthplane/a_guardian_power.lua#L3) challenge, anything, ground, loudly, sifaye |

## T01542

**a mosscovered treant** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/growthplane/a_mosscovered_treant.lua)

NPC candidates 127014

**Inputs** · hail / searching / knowledge / wrong / answer / look / journey

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | player.Level \>= 55 → e.message:findi("hail") | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/growthplane/a_mosscovered_treant.lua#L4) incantations, searching, tireless, endless, welcome · greeting, question · variable |
| event\_say · 2>5 | player.Level \>= 55 → e.message:findi("searching") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/growthplane/a_mosscovered_treant.lua#L6) Conjurers, Summoners, enlightenment, knowledge, scribings, teachings, absolute |
| event\_say · 2>7 | player.Level \>= 55 → e.message:findi("knowledge") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/growthplane/a_mosscovered_treant.lua#L8) During, contributors, spectacular, contained, magicians, summoning |
| event\_say · 2>9 | player.Level \>= 55 → e.message:findi("wrong") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/growthplane/a_mosscovered_treant.lua#L10) Innoruuk, Dark, Intellectual, Arch, Magi, selfishness, attendance, intentions, arch-magi, conflicts |
| event\_say · 2>11 | player.Level \>= 55 → e.message:findi("answer") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/growthplane/a_mosscovered_treant.lua#L12) Elementalists, Skyshrine, progressed, continued, searching, decended, discover |
| event\_say · 2>13 | player.Level \>= 55 → e.message:findi("look") | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/growthplane/a_mosscovered_treant.lua#L14) assembled, unearthed, gesture, journey, waiting · directions |
| event\_say · 2>15 | player.Level \>= 55 → e.message:findi("journey") | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/growthplane/a_mosscovered_treant.lua#L16) Search, Arch-mages, Enlightenment, Arcane, Mastery, construct, teachings, remains, closer, myself · request · variable |
| event\_trade · 24 | Tome of Elemental Understanding #31435 + Tome of Elemental Cognizance #31436 + Tome of Elemental Contemplation #31437 + Tome of Elemental Thought #31438 and player.Level \>= 55 | [L25 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/growthplane/a_mosscovered_treant.lua#L25) whispers, hushed, speaks, words, tops • QuestReward Chord of Vines #1224 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01543

**a mumbling totem man** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/growthplane/a_mumbling_totem_man.lua)

NPC candidates 127046

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_waypoint\_arrive · 2 | e.wp == 1 and NPC.Grid == 12 | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/growthplane/a_mumbling_totem_man.lua#L3) mumbles, clicks, itself, stares, totem |
| event\_waypoint\_arrive · 4 | e.wp == 1 and NPC.Grid == 13 | [L5 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/growthplane/a_mumbling_totem_man.lua#L5) ancient, circles, clicks, itself, totem |

## T01544

**a protector of growth** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/growthplane/a_protector_of_growth.lua)

NPC candidates 127003

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · 2 | eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(127005) == false | set\_timer "chance", 1000 |
| event\_timer · 8 | e.timer == "chance" | stop\_timer "chance" |
| event\_timer · 8>10 | e.timer == "chance" → math.random(2) == 1 | spawn2 #a\_protector\_of\_growth · 127005, 0, 0, -1006, -196, 45, 0 |

## T01545

**a reverent treant** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/growthplane/a_reverent_treant.lua)

NPC candidates 127013

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "hum", 30000 |
| event\_timer · - | — | [L6 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/growthplane/a_reverent_treant.lua#L6) Its, cracking, whispers, humming, rumbles, strange · variable |

## T01546

**a thifling orator** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/growthplane/a_thifling_orator.lua)

NPC candidates 127041

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "hum", 180000 |
| event\_timer · - | — | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/growthplane/a_thifling_orator.lua#L6) Step, Dont, forgets, forget, growth, three, four |

## T01530

**a thifling sprite** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/growthplane/%23a_thifling_sprite.lua)

NPC candidates 127009

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "hum", 45000 |
| event\_timer · - | — | [L6 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/growthplane/%23a_thifling_sprite.lua#L6) unintelligeble, collection, language, simulate, supposed |

## T01531

**Ail the Elder** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/growthplane/Ail_the_Elder.lua)

NPC candidates 127020

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | call\_zone\_to\_assist call\_zone\_to\_assist NPC, player • set\_timer "come", 300000 |
| event\_combat · 5 | otherwise | stop\_timer "come" |
| event\_timer · 11 | e.timer == "come" | [L12 Shout](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/growthplane/Ail_the_Elder.lua#L12) Creations, Tunare, needed • call\_zone\_to\_assist call\_zone\_to\_assist NPC, player |
| call\_zone\_to\_assist · 25>27>29 | npc\_list ~= nil → include\_npc\_list\[npc.NPCTypeID\] ~= nil → npc.valid | MoveTo e\_self.X, e\_self.Y, e\_self.Z, 0, false |
| call\_zone\_to\_assist · 25>27>29>31 | npc\_list ~= nil → include\_npc\_list\[npc.NPCTypeID\] ~= nil → npc.valid → show\_debug | [L31 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/growthplane/Ail_the_Elder.lua#L31) adding, npcid, valid, hate · variable |
| call\_zone\_to\_assist · 25>27>32>33 | npc\_list ~= nil → include\_npc\_list\[npc.NPCTypeID\] ~= nil → otherwise → show\_debug | [L33 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/growthplane/Ail_the_Elder.lua#L33) invalid, unable, npcid, hate · variable |
| call\_zone\_to\_assist · 25>35>36 | npc\_list ~= nil → otherwise → show\_debug | [L36 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/growthplane/Ail_the_Elder.lua#L36) excluded, adding, npcid, hate · variable |

## T01532

**Ancient Totem** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/growthplane/Ancient_Totem.lua)

NPC candidates 127047

**Inputs** · hail / magic / scroll / hope / hero

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | player.Level \>= 55 → e.message:findi("hail") | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/growthplane/Ancient_Totem.lua#L4) infestation, necessary, offensive, strangers, enemies · greeting |
| event\_say · 2>5 | player.Level \>= 55 → e.message:findi("magic") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/growthplane/Ancient_Totem.lua#L6) Since, enlightenment, channelers, describing, knowledge, necessary |
| event\_say · 2>7 | player.Level \>= 55 → e.message:findi("scroll") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/growthplane/Ancient_Totem.lua#L8) Tome, Dragon, Necropolis, Lel, Farthok, incantations, channeler, teachings, complete, ancient |
| event\_say · 2>9 | player.Level \>= 55 → e.message:findi("hope") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/growthplane/Ancient_Totem.lua#L10) discovered, sometime, scrolls, hero, hope · question · variable |
| event\_say · 2>11 | player.Level \>= 55 → e.message:findi("hero") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/growthplane/Ancient_Totem.lua#L12) Dragon, Necropolis, immediately, difficutly, retrieved, confines, ancient · request, directions |
| event\_trade · 20 | Scroll of Enlightenment #31440 + Scroll of Insight #31442 + Scroll of Knowledge #31441 + Scroll of Power #31439 and player.Level \>= 55 | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/growthplane/Ancient_Totem.lua#L21) gratitude, scrolls, friend, future, serve · request, gratitude • QuestReward Visage of Life #1324 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01533

**Fayl Everstrong** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/growthplane/Fayl_Everstrong.lua)

NPC candidates 127018

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | call\_zone\_to\_assist call\_zone\_to\_assist NPC, player • set\_timer "come", 300000 |
| event\_combat · 5 | otherwise | stop\_timer "come" |
| event\_timer · 11 | e.timer == "come" | [L12 Shout](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/growthplane/Fayl_Everstrong.lua#L12) Entoling, hordes • call\_zone\_to\_assist call\_zone\_to\_assist NPC, player |
| call\_zone\_to\_assist · 25>27>29 | npc\_list ~= nil → include\_npc\_list\[npc.NPCTypeID\] ~= nil → npc.valid | MoveTo e\_self.X, e\_self.Y, e\_self.Z, 0, false |
| call\_zone\_to\_assist · 25>27>29>31 | npc\_list ~= nil → include\_npc\_list\[npc.NPCTypeID\] ~= nil → npc.valid → show\_debug | [L31 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/growthplane/Fayl_Everstrong.lua#L31) adding, npcid, valid, hate · variable |
| call\_zone\_to\_assist · 25>27>32>33 | npc\_list ~= nil → include\_npc\_list\[npc.NPCTypeID\] ~= nil → otherwise → show\_debug | [L33 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/growthplane/Fayl_Everstrong.lua#L33) invalid, unable, npcid, hate · variable |
| call\_zone\_to\_assist · 25>35>36 | npc\_list ~= nil → otherwise → show\_debug | [L36 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/growthplane/Fayl_Everstrong.lua#L36) excluded, adding, npcid, hate · variable |

## T01534

**Guardian of Takish** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/growthplane/Guardian_of_Takish.lua)

NPC candidates 127035

**Inputs** · hail / knight / assist / templar / aid

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | player.Level \>= 55 → e.message:findi("hail") | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/growthplane/Guardian_of_Takish.lua#L4) Tunare, templars, wondrous, knights, serving, indeed · variable |
| event\_say · 2>5 | player.Level \>= 55 → e.message:findi("knight") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/growthplane/Guardian_of_Takish.lua#L6) Fortune, Prince, Hate, corruption, continent, corrupter, spreading, assist · question |
| event\_say · 2>7 | player.Level \>= 55 → e.message:findi("assist") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/growthplane/Guardian_of_Takish.lua#L8) Seek, Wakening, Lands, performing, corrupter, evidence, reported, wildlife · request, hunt, directions |
| event\_say · 2>9 | player.Level \>= 55 → e.message:findi("templar") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/growthplane/Guardian_of_Takish.lua#L10) Wakening, Lands, Templar, corruption, warbringer, defoliate, followers, supplied · question |
| event\_say · 2>11 | player.Level \>= 55 → e.message:findi("aid") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/growthplane/Guardian_of_Takish.lua#L12) Excellent, Gather, Kael, creations, properly, dispose, return, idols · request |
| event\_trade · 20 | Fleshless Skull #31427 + Corrupted Fauns Skin #31430 + Corrupted Panther Skin #31429 + Corrupted Unicorns Skin #31428 and player.Level \>= 55 | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/growthplane/Guardian_of_Takish.lua#L21) Tunare's, blessing, wisely, item, thee · request • QuestReward Natures Defender #1209 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · 23 | Idol of Corruption #31432 + Idol of Decay #31434 + Idol of Disease #31431 + Idol of Erosion #31433 and player.Level \>= 55 | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/growthplane/Guardian_of_Takish.lua#L24) Tunare's, blessing, wisely, item, thee · request • QuestReward Symbol of Tunarian Worship #1223 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01548

**keeper of the glades** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/growthplane/keeper_of_the_glades.lua)

NPC candidates 127016

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | call\_zone\_to\_assist call\_zone\_to\_assist NPC, player • set\_timer "come", 300000 |
| event\_combat · 5 | otherwise | stop\_timer "come" |
| event\_timer · 11 | e.timer == "come" | [L12 Shout](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/growthplane/keeper_of_the_glades.lua#L12) Invaders, Kill, Drive, crush, tooth, claw · hunt • call\_zone\_to\_assist call\_zone\_to\_assist NPC, player |
| call\_zone\_to\_assist · 25>27>29 | npc\_list ~= nil → include\_npc\_list\[npc.NPCTypeID\] ~= nil → npc.valid | MoveTo e\_self.X, e\_self.Y, e\_self.Z, 0, false |
| call\_zone\_to\_assist · 25>27>29>31 | npc\_list ~= nil → include\_npc\_list\[npc.NPCTypeID\] ~= nil → npc.valid → show\_debug | [L31 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/growthplane/keeper_of_the_glades.lua#L31) adding, npcid, valid, hate · variable |
| call\_zone\_to\_assist · 25>27>32>33 | npc\_list ~= nil → include\_npc\_list\[npc.NPCTypeID\] ~= nil → otherwise → show\_debug | [L33 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/growthplane/keeper_of_the_glades.lua#L33) invalid, unable, npcid, hate · variable |
| call\_zone\_to\_assist · 25>35>36 | npc\_list ~= nil → otherwise → show\_debug | [L36 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/growthplane/keeper_of_the_glades.lua#L36) excluded, adding, npcid, hate · variable |

## T01535

**Prince Thirneg** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/growthplane/Prince_Thirneg.lua)

NPC candidates 127096

**Inputs** · hail / gelistial / lithiniath / phat lewt

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/growthplane/Prince_Thirneg.lua#L3) Salutations, Prince, Tunarean, Court, Tunares, creations, blessed, brings, sacred, most · question · variable |
| event\_say · 4 | e.message:findi("gelistial") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/growthplane/Prince_Thirneg.lua#L5) Gelistial, Lady, Unfortunately, responsibility, prevents, meeting, duties, people |
| event\_say · 6 | e.message:findi("lithiniath") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/growthplane/Prince_Thirneg.lua#L7) Lithiniath, Fizzlethorpe, Bristlebane, Lithiniaths, reflection, delusions, physical, replaced, unicorns · conflict |
| event\_say · 8 | e.message:findi("phat lewt") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/growthplane/Prince_Thirneg.lua#L10) selfishness, downfall, lewtz', phat · directions |

## T01536

**Rumbleroot** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/growthplane/Rumbleroot.lua)

NPC candidates 127019

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | call\_zone\_to\_assist call\_zone\_to\_assist NPC, player • set\_timer "come", 300000 |
| event\_combat · 5 | otherwise | stop\_timer "come" |
| event\_timer · 11 | e.timer == "come" | [L12 Shout](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/growthplane/Rumbleroot.lua#L12) Spirits, groves, needed • call\_zone\_to\_assist call\_zone\_to\_assist NPC, player |
| call\_zone\_to\_assist · 25>27>29 | npc\_list ~= nil → include\_npc\_list\[npc.NPCTypeID\] ~= nil → npc.valid | MoveTo e\_self.X, e\_self.Y, e\_self.Z, 0, false |
| call\_zone\_to\_assist · 25>27>29>31 | npc\_list ~= nil → include\_npc\_list\[npc.NPCTypeID\] ~= nil → npc.valid → show\_debug | [L31 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/growthplane/Rumbleroot.lua#L31) adding, npcid, valid, hate · variable |
| call\_zone\_to\_assist · 25>27>32>33 | npc\_list ~= nil → include\_npc\_list\[npc.NPCTypeID\] ~= nil → otherwise → show\_debug | [L33 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/growthplane/Rumbleroot.lua#L33) invalid, unable, npcid, hate · variable |
| call\_zone\_to\_assist · 25>35>36 | npc\_list ~= nil → otherwise → show\_debug | [L36 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/growthplane/Rumbleroot.lua#L36) excluded, adding, npcid, hate · variable |

## T01549

**script init** · shared · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/growthplane/script_init.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | load\_encounter "Tunare" |

## T01537

**Treah Greenroot** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/growthplane/Treah_Greenroot.lua)

NPC candidates 127021

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | call\_zone\_to\_assist call\_zone\_to\_assist NPC, player • set\_timer "come", 300000 |
| event\_combat · 5 | otherwise | stop\_timer "come" |
| event\_timer · 11 | e.timer == "come" | [L12 Shout](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/growthplane/Treah_Greenroot.lua#L12) Sylvan, protectors, glades, call • call\_zone\_to\_assist call\_zone\_to\_assist NPC, player |
| call\_zone\_to\_assist · 25>27>29 | npc\_list ~= nil → include\_npc\_list\[npc.NPCTypeID\] ~= nil → npc.valid | MoveTo e\_self.X, e\_self.Y, e\_self.Z, 0, false |
| call\_zone\_to\_assist · 25>27>29>31 | npc\_list ~= nil → include\_npc\_list\[npc.NPCTypeID\] ~= nil → npc.valid → show\_debug | [L31 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/growthplane/Treah_Greenroot.lua#L31) adding, npcid, valid, hate · variable |
| call\_zone\_to\_assist · 25>27>32>33 | npc\_list ~= nil → include\_npc\_list\[npc.NPCTypeID\] ~= nil → otherwise → show\_debug | [L33 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/growthplane/Treah_Greenroot.lua#L33) invalid, unable, npcid, hate · variable |
| call\_zone\_to\_assist · 25>35>36 | npc\_list ~= nil → otherwise → show\_debug | [L36 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/growthplane/Treah_Greenroot.lua#L36) excluded, adding, npcid, hate · variable |

## T01547

**Tunare** · dialogue, encounter · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/growthplane/encounters/Tunare.lua)

NPC candidates 127097, 127001, 127002

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| TunareSpawn · - | — | set\_timer "SpawnTunare", 1000 |
| TunareTimer · 6 | e.timer == "SpawnTunare" | stop\_timer "SpawnTunare" • unique\_spawn #\_Tunare · 127001, 0, 0, -1632, 1525, 206, 0 |
| TunareSignal · 13 | e.signal == 1 | unique\_spawn #Tunare · 127002, 0, 0, -247, 1609, -40, 424 • depop 127001 |
| TunareSignal · 16 | e.signal == 2 | unique\_spawn #\_Tunare · 127001, 0, 0, -1632, 1525, 206, 0 • depop 127002 |
| TunareSignal · 19 | e.signal == 3 | depop\_with\_timer |
| TunareCombat · 25 | e.joined | signal #BouncerMan · 127097, 1 |
| Tunare2Spawn · - | — | set\_timer "depop", 900000 |
| Tunare2Timer · 35 | e.timer == "depop" | stop\_timer "depop" • signal #BouncerMan · 127097, 2 |
| Tunare2Combat · 42 | e.joined | call\_zone\_to\_assist call\_zone\_to\_assist NPC, player |
| Tunare2Death · - | — | signal #BouncerMan · 127097, 3 |
| Tunare2Death · - | — | stop\_timer "depop" |
| call\_zone\_to\_assist · 67>69>71 | npc\_list ~= nil → exclude\_npc\_list\[npc.NPCTypeID\] == nil → npc.valid | MoveTo e\_self.X, e\_self.Y, e\_self.Z, 0, false |
| call\_zone\_to\_assist · 67>69>71>73 | npc\_list ~= nil → exclude\_npc\_list\[npc.NPCTypeID\] == nil → npc.valid → show\_debug | [L73 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/growthplane/encounters/Tunare.lua#L73) adding, npcid, valid, hate · variable |
| call\_zone\_to\_assist · 67>69>74>75 | npc\_list ~= nil → exclude\_npc\_list\[npc.NPCTypeID\] == nil → otherwise → show\_debug | [L75 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/growthplane/encounters/Tunare.lua#L75) invalid, unable, npcid, hate · variable |
| call\_zone\_to\_assist · 67>77>78 | npc\_list ~= nil → otherwise → show\_debug | [L78 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/growthplane/encounters/Tunare.lua#L78) excluded, adding, npcid, hate · variable |
| event\_encounter\_load · - | — | register\_npc\_event "Tunare" Event.spawn 127097 TunareSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "Tunare" Event.timer 127097 TunareTimer |
| event\_encounter\_load · - | — | register\_npc\_event "Tunare" Event.signal 127097 TunareSignal |
| event\_encounter\_load · - | — | register\_npc\_event "Tunare" Event.combat 127001 TunareCombat |
| event\_encounter\_load · - | — | register\_npc\_event "Tunare" Event.spawn 127002 Tunare2Spawn |
| event\_encounter\_load · - | — | register\_npc\_event "Tunare" Event.timer 127002 Tunare2Timer |
| event\_encounter\_load · - | — | register\_npc\_event "Tunare" Event.combat 127002 Tunare2Combat |
| event\_encounter\_load · - | — | register\_npc\_event "Tunare" Event.death\_complete 127002 Tunare2Death |

## T01538

**Tunarean Earthmelder** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/growthplane/Tunarean_Earthmelder.lua)

NPC candidates 127042

**Inputs** · hail / giants / preserver / outrider

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "hum", 90000 |
| event\_timer · - | — | [L6 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/growthplane/Tunarean_Earthmelder.lua#L6) ground, pulse, roots, seems |
| event\_say · 10>11 | player.Level \>= 55 → e.message:findi("hail") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/growthplane/Tunarean_Earthmelder.lua#L12) Unfortunately, friend, giants, dealt, talk · greeting |
| event\_say · 10>13 | player.Level \>= 55 → e.message:findi("giants") | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/growthplane/Tunarean_Earthmelder.lua#L14) Tunare, continuing, continued, preserver, encroach, outrider |
| event\_say · 10>15 | player.Level \>= 55 → e.message:findi("preserver") | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/growthplane/Tunarean_Earthmelder.lua#L16) Noble, Scouts, Wakening, Lands, Seek, warbringer, preserver, wandering, involved, reported · request, hunt, directions |
| event\_say · 10>17 | player.Level \>= 55 → e.message:findi("outrider") | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/growthplane/Tunarean_Earthmelder.lua#L18) Wakening, Land, construction, responsible, building, overseer, disrupt · request, hunt, directions |
| event\_trade · 26 | Grenk's Head #31424 + Delar's Head #31425 + Bjek's Head #31426 + Derakor's Head #31423 and player.Level \>= 55 | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/growthplane/Tunarean_Earthmelder.lua#L27) forgotten, efforts, done, item · request · variable • QuestReward Gloves of Earthcrafting #1208 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · 29 | Frostgiant Overseers Head #31419 + Kallis' Head #31420 + A bloody protector of Zek's Head #31421 + A smashed protector of Zek's Head #31422 and player.Level \>= 55 | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/growthplane/Tunarean_Earthmelder.lua#L30) forgotten, efforts, done, item · request · variable • QuestReward Helm of the Tracker #1207 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01539

**Undogo Digolo** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/growthplane/Undogo_Digolo.lua)

NPC candidates 127015

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 3 | e.joined | HelpMe HelpMe e • set\_timer "help", 300000 |
| event\_combat · 6 | otherwise | stop\_timer "help" |
| event\_timer · 13 | e.timer == "help" | [L14 Shout](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/growthplane/Undogo_Digolo.lua#L14) Undogo, oldogo, daga, gaba • HelpMe HelpMe e |
| HelpMe · 29>33 | list → helpers\[npc.NPCTypeID\] and npc.valid | MoveTo NPC.X, NPC.Y, NPC.Z, 0, false |

