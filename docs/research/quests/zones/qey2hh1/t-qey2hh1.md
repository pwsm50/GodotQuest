# Western Plains of Karana · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a wandering spirit](#t03492) · [Basil](#t03440) · [Brenzl McMannus](#t03441) · [Brother Chintle](#t03442) · [Brother Estle](#t03443) · [Brother Trintle](#t03444) · [Chief Goonda](#t03445) · [Chrislin Baker](#t03446) · [Cleet Miller](#t03447) · [Cleet Miller Jr](#t03448) · [Draze Slashyn](#t03449) · [Einhorst McMannus](#t03450) · [Frostbite](#t03451) · [Furball Miller](#t03452) · [Ghoul Messenger](#t03453) · [Gindlin Toxfodder](#t03454) · [Gomo Limerin](#t03455) · [Grebin Sneztop](#t03456) · [Guard Donlan](#t03458) · [Guard McCluskey](#t03459) · [GuardTrig](#t03457) · [Habastash Gikin](#t03460) · [Henina Miller](#t03461) · [Innkeep Danin](#t03462) · [Innkeep Rislarn](#t03463) · [Junth McMannus](#t03464) · [Kobot Dellin](#t03465) · [Konia Swiftfoot](#t03466) · [Kyle Rinlin](#t03467) · [Lander Billkin](#t03468) · [Lars McMannus](#t03469) · [Lempeck Hargrin](#t03470) · [Linaya Sowlin](#t03471) · [Maldin the Old](#t03472) · [Maligar](#t03473) · [Minda](#t03474) · [Minya Coldtoes](#t03475) · [Misla McMannus](#t03476) · [Mistrana Two Notes](#t03477) · [Misty Storyswapper](#t03478) · [Paglan](#t03479) · [Parcil Vinder](#t03480) · [Quegin Hadder](#t03481) · [Renux Herkanor](#t03482) · [Rongol](#t03483) · [Ronly Jogmill](#t03484) · [Ryshon Hunsti](#t03485) · [Sera McMannus](#t03486) · [Tolony Marle](#t03487) · [Tukk](#t03488) · [Ulrich McMannus](#t03489) · [Vilnius the Small](#t03490) · [Yiz Pon](#t03491)

## T03492

**a wandering spirit** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/a_wandering_spirit.lua)

NPC candidates 12083

**Inputs** · hail / shield of falsehood / last path

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/a_wandering_spirit.lua#L3) regarding, brightly, interest, flashes, moment |
| event\_say · 5>6 | player:GetFactionValue(NPC) \>= 300 → e.message:findi("shield of falsehood") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/a_wandering_spirit.lua#L7) Marr's, Promise, Woe, Envy, Shield, Falsehood, Wield, accomplish, possession, fashioned, hoarding, together · variable • SummonCursorItem Shield of Falsehood #1679 |
| event\_say · 5>9 | player:GetFactionValue(NPC) \>= 300 → e.message:findi("last path") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/a_wandering_spirit.lua#L10) However, Emerald, Jungle, Show, determine, interest, troubles, ability, learned · directions • SummonCursorItem Sparkling Gem #1668 |
| event\_trade · - | — | [L19 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/a_wandering_spirit.lua#L19) passing, close, keep, test, work |
| event\_trade · 21 | player:GetFactionValue(NPC) \>= 100 and A Small Gem #1667 | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/a_wandering_spirit.lua#L22) Mountains, Rathe, instruct, quickly, shaman, hurry, call · directions • Faction Truespirit #404 100 • QuestReward none · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · 25 | player:GetFactionValue(NPC) \>= 200 and Marr's Promise #1675 + Woe #1676 + Envy #1677 | [L26 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/a_wandering_spirit.lua#L26) \[Shield of Falsehood / last path\] · Both, Mithaniel, Marr, Bertoxulous, Shield, Falsehood, righteousness, accordingly, unfortunate, belongings, possession · gratitude • Faction Truespirit #404 100 • QuestReward none · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · 29 | Obsidian Pebble #1669 + Marble Pebble #1670 | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/a_wandering_spirit.lua#L30) closest, spirits, strayed, failed, though • depop\_with\_timer |
| event\_trade · 32 | Obsidian Pebble #1669 | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/a_wandering_spirit.lua#L33) closest, spirits, strayed, failed, though • depop\_with\_timer |
| event\_trade · 35 | Marble Pebble #1670 | [L36 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/a_wandering_spirit.lua#L36) closest, spirits, strayed, failed, though |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03440

**Basil** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Basil.lua)

NPC candidates 12190

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 1200000 |
| event\_timer · 7 | e.timer == "depop" | depop |
| event\_combat · 13 | e.joined == true | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Basil.lua#L14) death · conflict • signal 12082, 1 • signal Frostbite · 12154, 1 |

## T03441

**Brenzl McMannus** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Brenzl_McMannus.lua)

NPC candidates 12096

**Inputs** · hail / halas / frostbite / ulrich / misla / einhorst / sera / lars / junth / wolves of the north / mother

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Brenzl_McMannus.lua#L3) Brenzl, mcmannus, talented, traveler, fishing, village · greeting, trade |
| event\_say · 4 | e.message:findi("halas") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Brenzl_McMannus.lua#L5) Halas, North, Everfrost, Peaks, barbarians, mighty, among, city, lies · directions |
| event\_say · 6 | e.message:findi("frostbite") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Brenzl_McMannus.lua#L7) Frostbite, trusty, found, wolf |
| event\_say · 8 | e.message:findi("ulrich") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Brenzl_McMannus.lua#L9) siblings, brother, oldest |
| event\_say · 10 | e.message:findi("misla") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Brenzl_McMannus.lua#L11) sister |
| event\_say · 12 | e.message:findi("einhorst") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Brenzl_McMannus.lua#L13) Halas, father · greeting |
| event\_say · 14 | e.message:findi("sera") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Brenzl_McMannus.lua#L15) youngest, sister, clan |
| event\_say · 16 | e.message:findi("lars") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Brenzl_McMannus.lua#L17) brother |
| event\_say · 18 | e.message:findi("junth") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Brenzl_McMannus.lua#L19) brother |
| event\_say · 20 | e.message:findi("wolves of the north") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Brenzl_McMannus.lua#L21) Wolves, North, Halas, Clan, Mess, barbarian, mcmannus, warriors, members · directions |
| event\_say · 22 | e.message:findi("mother") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Brenzl_McMannus.lua#L23) Unfortunately, Einhorst, Helsa, defending, reminded, father, killed, mother · standing |

## T03442

**Brother Chintle** · say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Brother_Chintle.lua)

NPC candidates 12144

**Inputs** · hail / rodcet / answers / oil / bertoxxulous / trintle / estle

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Brother_Chintle.lua#L3) \[Rodcet Nife / seek the answers to life\] · Blessed, Rodcet, Nife, followers, answers, life, seek · directions, question |
| event\_say · 4 | e.message:findi("rodcet") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Brother_Chintle.lua#L5) Qeynos, Visit, Temple, Life, Join, preserver · directions |
| event\_say · 6 | e.message:findi("answers") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Brother_Chintle.lua#L7) Temple, Life, Qeynos, answers, therein, found, visit, urge · request, directions • SummonCursorItem A Leaflet #18830 |
| event\_say · 9 | e.message:findi("oil") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Brother_Chintle.lua#L10) \[Brother Estle\] · Brother, Estle, merchant's, homestead, opposite, blessed, waiting · directions, question |
| event\_say · 11 | e.message:findi("bertoxxulous") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Brother_Chintle.lua#L12) Seek, damnation, knowledge, disease, eternal, spawn · directions |
| event\_say · 13 | e.message:findi("trintle") | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Brother_Chintle.lua#L14) Brother, Trintle, Priests, Life, Nomaria, Dosenar, Qeynos, Knights, Thunder, appeared, cleric, member, named, order |
| event\_say · 15 | e.message:findi("estle") | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Brother_Chintle.lua#L16) Brother, Estle, Temple, Life, merchant's, homestead, residents, acolytes, opposite |

## T03443

**Brother Estle** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Brother_Estle.lua)

NPC candidates 12043

**Inputs** · hail / prime healer / mass / blessed oil / temple of life / hayle / chintle / trintle

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_waypoint\_arrive · 7 | e.wp == 1 | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Brother_Estle.lua#L8) \[blessed oil\] · believe, blessed, wait |
| event\_waypoint\_arrive · 9 | e.wp == 2 or e.wp == 5 | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Brother_Estle.lua#L10) \[Prime Healer\] · Cleanse, Prime, Healer, Repent, sinners, found, souls, join, life |
| event\_say · 15 | e.message:findi("hail") | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Brother_Estle.lua#L16) \[Prime Healer / mass\] · Prime, Healer, cleanse, child, free, hope, life · greeting |
| event\_say · 17 | e.message:findi("prime healer") | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Brother_Estle.lua#L18) Rodcet, Nife, Prime, Healer, eternal, healing, healed, others, comes |
| event\_say · 19 | e.message:findi("mass") | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Brother_Estle.lua#L20) \[blessed oil\] · Mass, Temple, Life, services, blessed, waiting, attend, held |
| event\_say · 21 | e.message:findi("blessed oil") | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Brother_Estle.lua#L22) \[Temple of Life\] · High, Priestess, Jahnda, Temple, Life, Estle, direction, necessary, services, blessed, brother |
| event\_say · 23 | e.message:findi("temple of life") | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Brother_Estle.lua#L24) Temple, Life, Rodcet, Nife, North, Qeynos, followers, greatest, services, created, located · directions |
| event\_say · 25 | e.message:findi("hayle") | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Brother_Estle.lua#L26) Brother, Hayle, Plains, Karana, Prime, Healer, successful, convert, gnolls, losing, trying |
| event\_say · 27 | e.message:findi("chintle") | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Brother_Estle.lua#L28) Brother, Chintle, Temple, Life, residents, cleric, fellow, plains, sent |
| event\_say · 29 | e.message:findi("trintle") | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Brother_Estle.lua#L30) Brother, Trintle, Qeynos, extraordinary, disciple, beggars, mission, cleric |
| event\_trade · 37 | Blessed Oil Flask #13910 | [L38 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Brother_Estle.lua#L38) Brother, Hayle, Free, High, Priestess, Jahnda, converts, cleanse, gnoll's, belong, bodies · gratitude • Faction Priests of Life #341 15 • Faction Knights of Thunder #280 4 • Faction Guards of Qeynos #262 7 • Faction Bloodsabers #221 -3 • Faction Antonius Bayle #219 2 • QuestReward copper math.random(10) · silver math.random(0,5) · PrayerBeads #13911 · exp 800 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03444

**Brother Trintle** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Brother_Trintle.lua)

NPC candidates 12057

**Inputs** · hail / rodcet \| prime / chintle / estle / sewer

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Brother_Trintle.lua#L3) \[Rodcet Nife\] · Rodcet, Nife, disease, healthy, times, watch, keep · greeting |
| event\_say · 4 | e.message:findi("rodcet") or e.message:findi("prime") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Brother_Trintle.lua#L5) Rodcet, Nife, Temple, Life, Qeynos, bringer, healer, learn, ways · directions |
| event\_say · 6 | e.message:findi("chintle") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Brother_Trintle.lua#L7) Chintle, nothing, child, naive, care |
| event\_say · 8 | e.message:findi("estle") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Brother_Trintle.lua#L9) Brother, Estle, Rodcet, Nife, Maybe, Qeynos, run-of-the-mill, preaching, follower, change, sewers · directions |
| event\_say · 10 | e.message:findi("sewer") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Brother_Trintle.lua#L11) Qeynos, converting, beggars, myself, sewers, found · question |

## T03445

**Chief Goonda** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Chief_Goonda.lua)

NPC candidates 12068

**Inputs** · hail / enchantment of the stone

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Chief_Goonda.lua#L3) \[enchantment of the stone\] · enchantment, business, quite, stone, busy · greeting, question · variable |
| event\_say · 4 | e.message:findi("enchantment of the stone") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Chief_Goonda.lua#L5) believe, concern, none |

## T03446

**Chrislin Baker** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Chrislin_Baker.lua)

NPC candidates 12074

**Inputs** · hail / writing materials / paper

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Chrislin_Baker.lua#L5) materials, supplies, brought, writing, slowly · question |
| event\_say · 6 | e.message:findi("writing materials") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Chrislin_Baker.lua#L7) Qeynos, illusionist, enchanted, materials, capture, inspire · request |
| event\_say · 8 | e.message:findi("paper") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Chrislin_Baker.lua#L9) selling, someone, days |
| event\_trade · 16 | A Piece of Parchment #13063 + A Quill #13051 | [L17 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Chrislin_Baker.lua#L17) materials, cleaning, barrel, behind, person · gratitude • [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Chrislin_Baker.lua#L18) return, later · request • QuestReward Bandit Sash #12100 · XP 0 · coin 0c 0s 0g 0p • unique\_spawn Thrackin\_Griften · 12001, 0, 0, -11512, 763, 16, 135 • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03447

**Cleet Miller** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Cleet_Miller.lua)

NPC candidates 12108

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_waypoint\_arrive · 4 | e.wp == 6 | [L5 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Cleet_Miller.lua#L5) gathers, straw, bale |

## T03448

**Cleet Miller Jr** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Cleet_Miller_Jr.lua)

NPC candidates 12029

**Inputs** · hail / who \| what

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Cleet_Miller_Jr.lua#L3) grumbles, looks |
| event\_say · 4 | e.message:findi("who") or e.message:findi("what") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Cleet_Miller_Jr.lua#L5) Tiny, themselves, questions, feeling, chatty, fields · variable |
| event\_waypoint\_arrive · 14 | e.wp == 2 or e.wp == 9 | [L15 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Cleet_Miller_Jr.lua#L15) gathers, straw, bale |

## T03449

**Draze Slashyn** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Draze_Slashyn.lua)

NPC candidates 12181

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 14 | e.message:findi("hail") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Draze_Slashyn.lua#L15) Step, quarrel, aside |
| event\_spawn · - | — | move\_to -7756, -3726, 1 |

## T03450

**Einhorst McMannus** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Einhorst_McMannus.lua)

NPC candidates 12091

**Inputs** · hail / home / halas / searching for the fugitive / delivery / lion meat / frostbite / wolves of the north / helsa

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 13 | e.message:findi("hail") | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Einhorst_McMannus.lua#L14) \[our home\] · Clan, delivery, mcmannus, fishing, village, welcome · greeting, trade · variable |
| event\_say · 15 | e.message:findi("home") | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Einhorst_McMannus.lua#L16) \[Halas / lion meat / delivery\] · Halas, Everfrost, Peaks, presently, delivery, shipment, shipping, council |
| event\_say · 17 | e.message:findi("halas") | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Einhorst_McMannus.lua#L18) Halas, North, Everfrost, Peaks, barbarians, mighty, among, city, lies · directions |
| event\_say · 19 | e.message:findi("searching for the fugitive") | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Einhorst_McMannus.lua#L20) barbarian, scoundrel, haven't, someone, western · hunt, directions |
| event\_say · 21 | e.message:findi("delivery") | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Einhorst_McMannus.lua#L22) Aye, Apologize, somewhere, shipment, moment, delay, it's • SummonCursorItem Lion Meat Shipment #13961 |
| event\_say · 24 | e.message:findi("lion meat") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Einhorst_McMannus.lua#L25) Misla, Halas, instruct, splendid, deliver, friend, lion · request, directions, gratitude |
| event\_say · 26 | e.message:findi("frostbite") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Einhorst_McMannus.lua#L27) Frostbite, trusty, found, wolf |
| event\_say · 28 | e.message:findi("wolves of the north") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Einhorst_McMannus.lua#L29) Wolves, North, Halas, Clan, Mess, barbarian, mcmannus, warriors, members · directions |
| event\_say · 30 | e.message:findi("helsa") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Einhorst_McMannus.lua#L31) Crushed, remember, cyclops, greatly, brooon, every · directions, trade, question |
| event\_trade · 38 | A tattered note #18831 | [L39 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Einhorst_McMannus.lua#L39) Karana, Back, Shamans, Justice, shipment, clovers, almost, forgot, friend · directions • Faction Wolves of the North #320 1 • Faction Shamen of Justice #327 1 • Faction Merchants of Halas #328 1 • Faction Steel Warriors #311 1 • QuestReward Karana Clover Shipment #13962 · XP 1600 · coin math.random(9)c math.random(9)s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03451

**Frostbite** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Frostbite.lua)

NPC candidates 12154

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Frostbite.lua#L3) ruff |
| event\_trade · 10 | Regurgitonic #12139 | [L11 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Frostbite.lua#L11) spits, hand • Faction Wolves of the North #320 2 • Faction Shamen of Justice #327 1 • Faction Merchants of Halas #328 1 • Faction Steel Warriors #311 1 • QuestReward Koalindl Fish #13383 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 18 | Sweaty Shirt #12226 | [L19 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Frostbite.lua#L19) sweaty, barks, shirt, takes, whiff • set\_timer "go", 15000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_timer · 31 | e.timer == "go" | stop\_timer "go" • set\_timer "depop", 1200000 • unique\_spawn bad\_thief, 11, 0, random\_x, random\_y, 10, 0 |
| event\_timer · 31>38 | e.timer == "go" → mobtypeID | follow follow\_mob |
| event\_timer · 42 | e.timer == "depop" | depop\_with\_timer |
| event\_signal · - | — | move\_to -2236, -3532, 34, 110 |
| event\_signal · - | — | stop\_timer "depop" |

## T03452

**Furball Miller** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Furball_Miller.lua)

NPC candidates 12041

**Inputs** · hail / from.\* blackburrow / father / where.\* blackburrow

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Furball_Miller.lua#L3) \[father / Blackburrow\] · Hiya, Bark, Furball, Miller, Blackburrow, Qeynos, senseless, father's, fighting, course, father |
| event\_say · 4 | e.message:findi("from.\* blackburrow") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Furball_Miller.lua#L5) Blackburrow, Sabertooths, Qeynos, different, fighting, remember, realize, always |
| event\_say · 6 | e.message:findi("father") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Furball_Miller.lua#L7) \[from Blackburrow\] · Cleet, Henina, Miller, Blackburrow, children, remember, parents, raised, field |
| event\_say · 8 | e.message:findi("where.\* blackburrow") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Furball_Miller.lua#L9) Blackburrow, Bark, northwest, stubborn, wouldn't, folks, wish · variable |
| event\_waypoint\_arrive · 14 | e.wp == 4 | [L15 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Furball_Miller.lua#L15) gathers, straw, bale |

## T03453

**Ghoul Messenger** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Ghoul_Messenger.lua)

NPC candidates 12003

See the source for control flow or shared behavior.

## T03454

**Gindlin Toxfodder** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Gindlin_Toxfodder.lua)

NPC candidates 12011

**Inputs** · hail / death juice

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Gindlin_Toxfodder.lua#L5) \[death juice\] · formalities, precious, couple, search, death · conflict |
| event\_say · 6 | e.message:findi("death juice") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Gindlin_Toxfodder.lua#L7) Spider, 20, Qeynos, Crow's, Crow, North, purchased, banished, favorite, yourself, special · directions, trade |
| event\_trade · - | — | [L13 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Gindlin_Toxfodder.lua#L13) Crow's, 20, special, bottle, didn't, pieces, spider · trade, question |
| event\_trade · 15 | A Spider Venom Sac #14018 + A Spider Venom Sac #14018 + Crow's Special Brew #13799 + gold 20 | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Gindlin_Toxfodder.lua#L16) Hopefully, Circle, Unseen, Hands, care, less • QuestReward Spider Venom #14015 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03455

**Gomo Limerin** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Gomo_Limerin.lua)

NPC candidates 12155

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Gomo_Limerin.lua#L7) Temple, Life, paladins, race, talk |

## T03456

**Grebin Sneztop** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Grebin_Sneztop.lua)

NPC candidates 12130

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Grebin_Sneztop.lua#L7) Temple, Thunder, paladins, quickest, falling, grains, prove |

## T03458

**Guard Donlan** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Guard_Donlan.lua)

NPC candidates 12147

**Inputs** · hail / travel tax

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Guard_Donlan.lua#L3) \[travel tax\] · informed, traveler, welcome, travel · directions, greeting, question |
| event\_say · 4 | e.message:findi("travel tax") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Guard_Donlan.lua#L5) Karana, 1, privilege, highways, travel, guess, roads · directions, trade, question |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_signal · 15 | e.signal == 1 | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Guard_Donlan.lua#L16) Time, Ahhh, Qeynos, Guard, nothing, better, weight, push • start 19 |
| event\_waypoint\_arrive · 22 | e.wp == 1 | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Guard_Donlan.lua#L23) Unless, Qeynos, Guard, continue, mcmannus, percent, routine, course · request, question • signal Sera\_McMannus · 12095, 1 |
| event\_waypoint\_arrive · 25 | e.wp == 2 | move\_to -2042, -2912, 44, 164, true |

## T03459

**Guard McCluskey** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Guard_McCluskey.lua)

NPC candidates 12090

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 6 | e.signal == 1 | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Guard_McCluskey.lua#L7) Time, Ahhh, Qeynos, Guard, nothing, better, weight, push • start 18 |
| event\_signal · 9 | e.signal == 2 | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Guard_McCluskey.lua#L10) untalented, voiceless, another, happens, bard |
| event\_waypoint\_arrive · 15 | e.wp == 1 | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Guard_McCluskey.lua#L16) Storyswapper, You'd, attached, dungeon, forced, week's, bard · greeting, trade, question • signal Misty\_Storyswapper · 12100, 1 |
| event\_waypoint\_arrive · 18 | e.wp == 2 | move\_to -2026, -2926, 44, 223, true |

## T03457

**GuardTrig** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/GuardTrig.lua)

NPC candidates 12192

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | signal Guard\_McCluskey · 12090, 1 |
| event\_spawn · - | — | signal Guard\_Donlan · 12147, 1 |

## T03460

**Habastash Gikin** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Habastash_Gikin.lua)

NPC candidates 12124

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Habastash_Gikin.lua#L7) Temple, Thunder, paladins, quickest, falling, grains, prove |

## T03461

**Henina Miller** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Henina_Miller.lua)

NPC candidates 12026

**Inputs** · hail / cleet / kids / junior / furball / tiny / scarecrow / chanda \| baobob

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Henina_Miller.lua#L5) \[Cleet / scarecrows\] · Miller, Farmstead, Cleet, Karana, Norrath, Admire, scarecrows, welcome, finest, grains, plains · greeting · variable |
| event\_say · 6 | e.message:findi("cleet") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Henina_Miller.lua#L7) \[kids\] · Cleet, provides, husband, worker, hard, kids |
| event\_say · 8 | e.message:findi("kids") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Henina_Miller.lua#L9) \[Cleet Junior / Furball / Chanda / Baobob / Tiny\] · Cleet, Junior, Furball, Chanda, Baobob, Tiny, children, youngest, little, oldest, second |
| event\_say · 10 | e.message:findi("junior") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Henina_Miller.lua#L11) Cleet, Junior, Miller, interested, adventure, actually, problem, farmer · conflict |
| event\_say · 12 | e.message:findi("furball") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Henina_Miller.lua#L13) \[Tiny\] · Furball, Tiny, Blackburrow, couldn't, defeated, remember, adopted, doesn't · hunt |
| event\_say · 14 | e.message:findi("tiny") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Henina_Miller.lua#L15) \[Cleet\] · Tiny, Cleet, Miller, hooligans, adopted, rescued, heroic, pester · hunt |
| event\_say · 16 | e.message:findi("scarecrow") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Henina_Miller.lua#L17) Yep, Cleet, Hutchison's, lightstones, scarecrows, described, different, scarecrow |
| event\_say · 18 | e.message:findi("chanda") or e.message:findi("baobob") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Henina_Miller.lua#L19) Chanda, Baobob, They're, Tiny, sometimes, sleeping, adopted, careers, growing · directions, conflict |
| event\_trade · 26 | Sack of Hay #13990 | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Henina_Miller.lua#L27) Tiny, quite, tired, gets · gratitude • Faction Karana Residents #345 1 • Faction Guards of Qeynos #262 1 • Faction Priests of Life #341 1 • Faction Knights of Thunder #280 1 • QuestReward none · XP 100 · coin math.random(5)c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03462

**Innkeep Danin** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Innkeep_Danin.lua)

NPC candidates 12102

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Innkeep_Danin.lua#L3) You'll, stocked, welcome, normal, plague, things · greeting · variable |
| event\_trade · 10 | Full Muffin Crate #1839 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Innkeep_Danin.lua#L11) Karana, gratitude, together, deepest, muffins, payment • Faction Merchants of Qeynos #291 2 • Faction Circle of Unseen Hands #223 -1 • Faction Antonius Bayle #219 1 • Faction Coalition of Tradefolk #229 1 • Faction Guards of Qeynos #262 1 • QuestReward gold math.random(5,8) · exp 500 |
| event\_trade · 18 | Bag of Bread Loaves #1838 | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Innkeep_Danin.lua#L19) finally, payment, shelves, bread, fresh · standing • Faction Merchants of Qeynos #291 4 • Faction Circle of Unseen Hands #223 -1 • Faction Antonius Bayle #219 1 • Faction Coalition of Tradefolk #229 1 • Faction Guards of Qeynos #262 1 • QuestReward gold math.random(5,8) · platinum math.random(1,2) · exp 500 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03463

**Innkeep Rislarn** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Innkeep_Rislarn.lua)

NPC candidates 12103

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Innkeep_Rislarn.lua#L3) You'll, stocked, welcome, normal, plague, things · greeting · variable |
| event\_trade · 10 | Full Muffin Crate #1839 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Innkeep_Rislarn.lua#L11) Karana, gratitude, together, deepest, muffins, payment • Faction Merchants of Qeynos #291 2 • Faction Circle of Unseen Hands #223 -1 • Faction Antonius Bayle #219 1 • Faction Coalition of Tradefolk #229 1 • Faction Guards of Qeynos #262 1 • QuestReward gold math.random(5,8) · exp 500 |
| event\_trade · 18 | Bag of Bread Loaves #1838 | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Innkeep_Rislarn.lua#L19) finally, payment, shelves, bread, fresh · standing • Faction Merchants of Qeynos #291 4 • Faction Circle of Unseen Hands #223 -1 • Faction Antonius Bayle #219 1 • Faction Coalition of Tradefolk #229 1 • Faction Guards of Qeynos #262 1 • QuestReward gold math.random(5,8) · platinum math.random(1,2) · exp 500 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03464

**Junth McMannus** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Junth_McMannus.lua)

NPC candidates 12101

**Inputs** · hail / halas / frostbite / ulrich / misla / einhorst / sera / brenzl / lars / wolves of the north / mother

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Junth_McMannus.lua#L3) meet |
| event\_say · 4 | e.message:findi("halas") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Junth_McMannus.lua#L5) Halas, North, Everfrost, Peaks, barbarians, mighty, among, city, lies · directions |
| event\_say · 6 | e.message:findi("frostbite") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Junth_McMannus.lua#L7) Frostbite, trusty, found, wolf |
| event\_say · 8 | e.message:findi("ulrich") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Junth_McMannus.lua#L9) siblings, brother, oldest |
| event\_say · 10 | e.message:findi("misla") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Junth_McMannus.lua#L11) sister |
| event\_say · 12 | e.message:findi("einhorst") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Junth_McMannus.lua#L13) Halas, father · greeting |
| event\_say · 14 | e.message:findi("sera") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Junth_McMannus.lua#L15) youngest, sister, clan |
| event\_say · 16 | e.message:findi("brenzl") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Junth_McMannus.lua#L17) brother, bowyer, maker, fine |
| event\_say · 18 | e.message:findi("lars") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Junth_McMannus.lua#L19) brother |
| event\_say · 20 | e.message:findi("wolves of the north") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Junth_McMannus.lua#L21) Wolves, North, Halas, Clan, Mess, barbarian, mcmannus, warriors, members · directions |
| event\_say · 22 | e.message:findi("mother") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Junth_McMannus.lua#L23) Unfortunately, Einhorst, Helsa, defending, reminded, father, killed, mother · standing |

## T03465

**Kobot Dellin** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Kobot_Dellin.lua)

NPC candidates 12165

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Kobot_Dellin.lua#L7) Temple, Life, paladins, race, talk |

## T03466

**Konia Swiftfoot** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Konia_Swiftfoot.lua)

NPC candidates 12117

**Inputs** · hail / like to participate / ready

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 11 | e.message:findi("hail") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Konia_Swiftfoot.lua#L12) participate, contest, hosting, running, relay · greeting, question · variable |
| event\_say · 13 | e.message:findi("like to participate") | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Konia_Swiftfoot.lua#L14) music, prize, ready, sheet, silly |
| event\_say · 15 | e.message:findi("ready") | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Konia_Swiftfoot.lua#L16) Run, Misty, Thicket, Fajio, Knejo, Hurry, torch, fast, hand • SummonCursorItem Torch of Misty #20532 |
| event\_trade · 24 | Proof of Speed #20379 | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Konia_Swiftfoot.lua#L25) Excellent, Mahlin, instrument, signature, wonderful, probably, valuable • QuestReward Maestro's Symphony Page 24 Top #20376 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · 27 | Mahlin's Mystical Bongos #20366 | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Konia_Swiftfoot.lua#L28) Mahlin's, signature, anyway, bongos, really, can't • QuestReward Maestro's Symphony Page 24 Bottom #20383 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03467

**Kyle Rinlin** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Kyle_Rinlin.lua)

NPC candidates 12159

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Kyle_Rinlin.lua#L7) Temple, Thunder, paladins, quickest, falling, grains, prove |

## T03468

**Lander Billkin** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Lander_Billkin.lua)

NPC candidates 12166

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Lander_Billkin.lua#L7) Temple, Life, paladins, race, talk |

## T03469

**Lars McMannus** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Lars_McMannus.lua)

NPC candidates 12093

**Inputs** · hail / halas / frostbite / ulrich / misla / einhorst / sera / brenzl / junth / wolves of the north / mother

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Lars_McMannus.lua#L3) Lars, Clan, mcmannus · greeting |
| event\_say · 4 | e.message:findi("halas") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Lars_McMannus.lua#L5) Halas, North, Everfrost, Peaks, barbarians, mighty, among, city, lies · directions |
| event\_say · 6 | e.message:findi("frostbite") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Lars_McMannus.lua#L7) Frostbite, trusty, found, wolf |
| event\_say · 8 | e.message:findi("ulrich") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Lars_McMannus.lua#L9) siblings, brother, oldest |
| event\_say · 10 | e.message:findi("misla") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Lars_McMannus.lua#L11) sister |
| event\_say · 12 | e.message:findi("einhorst") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Lars_McMannus.lua#L13) Halas, father · greeting |
| event\_say · 14 | e.message:findi("sera") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Lars_McMannus.lua#L15) youngest, sister, clan |
| event\_say · 16 | e.message:findi("brenzl") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Lars_McMannus.lua#L17) brother, bowyer, maker, fine |
| event\_say · 18 | e.message:findi("junth") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Lars_McMannus.lua#L19) brother |
| event\_say · 20 | e.message:findi("wolves of the north") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Lars_McMannus.lua#L21) Wolves, North, Halas, Clan, Mess, barbarian, mcmannus, warriors, members · directions |
| event\_say · 22 | e.message:findi("mother") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Lars_McMannus.lua#L23) Unfortunately, Einhorst, Helsa, defending, reminded, father, killed, mother · standing |

## T03470

**Lempeck Hargrin** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Lempeck_Hargrin.lua)

NPC candidates 12080

**Inputs** · hail / come down / potion

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Lempeck_Hargrin.lua#L3) \[come down\] · Gree, Don't, close, tings, down, i've · question |
| event\_say · 4 | e.message:findi("come down") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Lempeck_Hargrin.lua#L5) \[potion\] · Ever, Qeynos, strength, feeling, potion, since, gone |
| event\_say · 6 | e.message:findi("potion") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Lempeck_Hargrin.lua#L7) \[potion is my last chance\] · Temple, Life, Astaed, Wemor, informed, potions, chance, potion, last |
| event\_trade · 15 | Prime Healer Potion #13954 | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Lempeck_Hargrin.lua#L16) Astaed, Wemor, Rodcet, Nife, madness, nearing, sending, better, donate · request, gratitude • Faction Priests of Life #341 1 • Faction Knights of Thunder #280 1 • Faction Guards of Qeynos #262 1 • Faction Bloodsabers #221 -1 • Faction Antonius Bayle #219 1 • QuestReward Rusty Scythe #13970 · XP 50000 · coin 0c 0s 0g 0p |
| event\_trade · 24 | Prime Healer Potion #13955 | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Lempeck_Hargrin.lua#L25) Aaaarrrgh, nnnnghhh, fear, kill, late · hunt • attack player.Name • Faction Priests of Life #341 10 • Faction Knights of Thunder #280 3 • Faction Guards of Qeynos #262 5 • Faction Bloodsabers #221 -2 • Faction Antonius Bayle #219 1 • QuestReward none · XP 50000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03471

**Linaya Sowlin** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Linaya_Sowlin.lua)

NPC candidates 12088

**Inputs** · hail / note / unkempt druids / move from the jaggedpine

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 11 | e.message:findi("hail") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Linaya_Sowlin.lua#L12) \[move from the Jaggedpine\] · Plains, Karana, Jaggedpine, especially, patrolled, sparsely, traveler, another · warning, greeting |
| event\_say · 13 | e.message:findi("note") | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Linaya_Sowlin.lua#L14) \[Unkempt Druids\] · Unkempt, Druids, Gerael, Woodone, Surefall, Glade, glimpse, chance, spoke, note, read |
| event\_say · 15 | e.message:findi("unkempt druids") | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Linaya_Sowlin.lua#L16) Unkempt, Druids, Jaggedpine, whereabouts, learned, rangers, anyone, crazed · hunt |
| event\_say · 17 | e.message:findi("move from the jaggedpine") | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Linaya_Sowlin.lua#L18) Jaggedpine, beautiful, farmhouse, inherited, believe, farmer |
| event\_trade · 25 | Flask of Nitrates #13945 | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Linaya_Sowlin.lua#L26) \[note / Unkempt Druids\] · Tunare, Unkempt, Druids, merchant, dropped, reading, fellow, nearby · hunt, gratitude • Faction Jaggedpine Treefolk #272 10 • Faction Protectors of Pine #302 2 • Faction QRG Protected Animals #343 1 • Faction Unkempt Druids #324 -2 • Faction Guards of Qeynos #262 1 • QuestReward none · XP 2000 · coin math.random(10)c math.random(10)s math.random(5)g 0p • unique\_spawn Draze\_Slashyn · 12181, 0, 0, -8000, -3400, 23, 102.9 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03472

**Maldin the Old** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Maldin_the_Old.lua)

NPC candidates 12138

**Inputs** · follower of karana / blessing / karana bandit

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("follower of karana") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Maldin_the_Old.lua#L3) Karana, Rainkeeper, follower, fertile, plains, keeps |
| event\_say · 4 | e.message:findi("blessing") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Maldin_the_Old.lua#L5) Karana, blessings, drinking, chalice, nothing, attain |
| event\_say · 6 | e.message:findi("karana bandit") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Maldin_the_Old.lua#L7) Karana, Within, Temple, Thunder, Qeynos, Cleric, Gehna, Paladin, Chesgard, spectacles, bounties, bandits, operate, bandit |
| event\_trade · 14 | A Full Chalice #12103 | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Maldin_the_Old.lua#L15) \[Karana bandits\] · Rainkeeper, Karana, Qeynos, operations, superior, bandits, chalice, getting · gratitude • Faction Karana Residents #345 5 • Faction Knights of Thunder #280 1 • Faction Guards of Qeynos #262 1 • Faction Priests of Life #341 1 • QuestReward An Empty Chalice #12104 · XP 2000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03473

**Maligar** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Maligar.lua)

NPC candidates 12076

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 6 | Note to Maligar #20368 | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Maligar.lua#L7) Hmmm, What's, Baenar, Maligar, Let's, She's, Ooops, Silly, already, wasn't, aware, guess, humor · hunt, conflict, question • AddToHateList player, 1 • spawn2 Maligars\_Enraged\_Doppleganger · 12173, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03474

**Minda** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Minda.lua)

NPC candidates 12151

**Inputs** · hail / follower of karana / blessing / karana bandit

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Minda.lua#L3) Nice, acquaintance, creatures, careful, plains, towers · warning, greeting |
| event\_say · 4 | e.message:findi("follower of karana") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Minda.lua#L5) Karana, Rainkeeper, follower, fertile, plains, keeps |
| event\_say · 6 | e.message:findi("blessing") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Minda.lua#L7) Karana, blessings, drinking, chalice, nothing, attain |
| event\_say · 8 | e.message:findi("karana bandit") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Minda.lua#L9) Karana, Within, Temple, Thunder, Qeynos, Cleric, Gehna, Paladin, Chesgard, spectacles, bounties, bandits, operate, bandit |
| event\_trade · 16 | A Full Chalice #12103 | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Minda.lua#L17) \[Karana bandits\] · Rainkeeper, Karana, Qeynos, operations, superior, bandits, chalice, getting · gratitude • Faction Karana Residents #345 5 • Faction Knights of Thunder #280 1 • Faction Guards of Qeynos #262 1 • Faction Priests of Life #341 1 • QuestReward An Empty Chalice #12104 · XP 2000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03475

**Minya Coldtoes** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Minya_Coldtoes.lua)

NPC candidates 12024

**Inputs** · follower of Karana / blanket / karana bandit

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("follower of Karana") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Minya_Coldtoes.lua#L3) Karana, Rainkeeper, follower, fertile, plains, keeps |
| event\_say · 4 | e.message:findi("blanket") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Minya_Coldtoes.lua#L5) Karana, blankets, frequent, paladins, blanket, deliver · request, directions, gratitude |
| event\_say · 6 | e.message:findi("karana bandit") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Minya_Coldtoes.lua#L7) Karana, Within, Temple, Thunder, Qeynos, Cleric, Gehna, Paladin, Chesgard, spectacles, bounties, bandits, operate, bandit |
| event\_trade · 14 | Temple Blankets #12102 | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Minya_Coldtoes.lua#L15) \[Karana bandits\] · Karana, Allow, Qeynos, provisions, protector, bandits, journey, operate · directions, gratitude • Faction Karana Residents #345 5 • Faction Guards of Qeynos #262 1 • Faction Priests of Life #341 1 • Faction Knights of Thunder #280 1 • Faction Circle of Unseen Hands #223 -1 • QuestReward none · XP 2000 · coin math.random(20)c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03476

**Misla McMannus** · say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Misla_McMannus.lua)

NPC candidates 12094

**Inputs** · hail / lion meat / halas / frostbite / ulrich / sera / einhorst / lars / brenzl / junth / wolves of the north

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Misla_McMannus.lua#L3) fishcakes, purchase, scrawny, muscle, frame · greeting |
| event\_say · 4 | e.message:findi("lion meat") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Misla_McMannus.lua#L5) Teria, Danos, Halas, deliver, o'danos, people, meet · request • SummonCursorItem Lion Meat Shipment #13961 |
| event\_say · 7 | e.message:findi("halas") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Misla_McMannus.lua#L8) Halas, North, Everfrost, Peaks, barbarians, mighty, among, city, lies · directions |
| event\_say · 9 | e.message:findi("frostbite") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Misla_McMannus.lua#L10) Frostbite, trusty, found, wolf |
| event\_say · 11 | e.message:findi("ulrich") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Misla_McMannus.lua#L12) siblings, brother, oldest |
| event\_say · 13 | e.message:findi("sera") | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Misla_McMannus.lua#L14) youngest, sister, clan |
| event\_say · 15 | e.message:findi("einhorst") | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Misla_McMannus.lua#L16) Halas, father · greeting |
| event\_say · 17 | e.message:findi("lars") | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Misla_McMannus.lua#L18) brother |
| event\_say · 19 | e.message:findi("brenzl") | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Misla_McMannus.lua#L20) brother, bowyer, maker, fine |
| event\_say · 21 | e.message:findi("junth") | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Misla_McMannus.lua#L22) brother |
| event\_say · 23 | e.message:findi("wolves of the north") | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Misla_McMannus.lua#L24) Wolves, North, Halas, Clan, Mess, barbarian, mcmannus, warriors, members · directions |

## T03477

**Mistrana Two Notes** · say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Mistrana_Two_Notes.lua)

NPC candidates 12118

**Inputs** · hail / mail \| deliver \| Qeynos / interested / deliver \| Qeynos

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Mistrana_Two_Notes.lua#L5) \[interested / mail\] · League, Antonican, Bards, delivering, interested, helping, mail · greeting, question · variable |
| event\_say · 6 | e.message:findi("mail") and not e.message:findi("deliver") and not e.message:findi("Qeynos") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Mistrana_Two_Notes.lua#L7) \[interested\] · League, Antonican, Bards, adventurers, interested, travelers, messages, central · trade, question |
| event\_say · 8 | e.message:findi("interested") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Mistrana_Two_Notes.lua#L9) \[deliver / Qeynos\] · Qeynos, messages, deliver, needs, mail · request, directions, question |
| event\_say · 10 | e.message:findi("deliver") or e.message:findi("Qeynos") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Mistrana_Two_Notes.lua#L11) Tralyn, Marsinger, Qeynos, compensate, troubles, letter, guild, bard · request, directions • SummonCursorItem A Bardic Letter (Qeynos) #18150 |

## T03478

**Misty Storyswapper** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Misty_Storyswapper.lua)

NPC candidates 12100

**Inputs** · hail / Guard McCluskey

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Misty_Storyswapper.lua#L3) Nice, Guard, mccluskey, fellow, inform, profit, bard · variable |
| event\_say · 4 | e.message:findi("Guard McCluskey") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Misty_Storyswapper.lua#L5) Guard, honorable, mccluskey, buried, boxed, stay · standing |
| event\_signal · 10 | e.signal == 1 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Misty_Storyswapper.lua#L11) Commander, Kane, Bayle, report, true • signal Guard\_McCluskey · 12090, 2 |

## T03479

**Paglan** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Paglan.lua)

NPC candidates 12191

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 1200000 |
| event\_timer · 7 | e.timer == "depop" | depop |
| event\_combat · 12 | e.joined == true | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Paglan.lua#L13) Raise, guard, talk • signal 12082, 1 • signal Frostbite · 12154, 1 |

## T03480

**Parcil Vinder** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Parcil_Vinder.lua)

NPC candidates 12171

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Parcil_Vinder.lua#L7) Temple, Life, paladins, race, talk |

## T03481

**Quegin Hadder** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Quegin_Hadder.lua)

NPC candidates 12164

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Quegin_Hadder.lua#L7) Temple, Thunder, paladins, quickest, falling, grains, prove |

## T03482

**Renux Herkanor** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Renux_Herkanor.lua)

NPC candidates 12032

**Inputs** · hail / ruined

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5>6 | player:GetFaction(NPC) \< 3 and player:GetSkill(56) \> 250 → e.message:findi("hail") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Renux_Herkanor.lua#L7) \[ruined\] · Master, Hanns, Grandmaster's, Vial, collection, replacing, shattered, assassin, snatched · hunt |
| event\_say · 5>8 | player:GetFaction(NPC) \< 3 and player:GetSkill(56) \> 250 → e.message:findi("ruined") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Renux_Herkanor.lua#L9) Fantastic, Bane, Burn, Essence, Sloth, Rage, Swiftness, Disorientation, Dimethyl, following, scareling, bottles, poisons, replace • SummonCursorItem Unfilled Box #17148 |
| event\_say · 12 | otherwise | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Renux_Herkanor.lua#L13) likes · standing |
| event\_trade · 20>21 | player:GetFaction(NPC) \< 3 → Grandmaster's Box #24072 | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Renux_Herkanor.lua#L22) Looks, Hopefully, Master, Hanns, Steamfront, Seal, assignment, everything, understand, sightings, assassin · request • Faction Circle of Unseen Hands #223 5 • Faction Merchants of Qeynos #291 -1 • Faction Corrupt Qeynos Guards #230 1 • Faction Citizens of Qeynos #5004 -1 • Faction Kane Bayle #273 1 • QuestReward Grandmaster Assassin's Seal #24073 · XP 200000 · coin 0c 0s 0g 0p • depop\_with\_timer |
| event\_trade · 20 | player:GetFaction(NPC) \< 3 | return\_items NPC, player, e.trade |
| event\_trade · 32 | otherwise | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Renux_Herkanor.lua#L33) likes · standing |

## T03483

**Rongol** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Rongol.lua)

NPC candidates 12107

**Inputs** · hail / follower of Karana / blanket / karana bandits

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Rongol.lua#L3) stopping, visitors, acres, fifty, waste |
| event\_say · 4 | e.message:findi("follower of Karana") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Rongol.lua#L5) Karana, Rainkeeper, follower, fertile, plains, keeps |
| event\_say · 6 | e.message:findi("blanket") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Rongol.lua#L7) Karana, blankets, frequent, paladins, blanket, deliver · request, directions, gratitude |
| event\_say · 8 | e.message:findi("karana bandits") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Rongol.lua#L9) Karana, Within, Temple, Thunder, Qeynos, Cleric, Gehna, Paladin, Chesgard, spectacles, bounties, bandits, operate, bandit |
| event\_trade · 16 | Temple Blankets #12102 | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Rongol.lua#L17) \[Karana bandits\] · Karana, Allow, Qeynos, provisions, protector, bandits, journey, operate · directions, gratitude • Faction Karana Residents #345 5 • Faction Guards of Qeynos #262 1 • Faction Priests of Life #341 1 • Faction Knights of Thunder #280 1 • QuestReward none · XP 2000 · coin math.random(20)c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03484

**Ronly Jogmill** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Ronly_Jogmill.lua)

NPC candidates 12170

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Ronly_Jogmill.lua#L7) Temple, Life, paladins, race, talk |

## T03485

**Ryshon Hunsti** · say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Ryshon_Hunsti.lua)

NPC candidates 12081

**Inputs** · hail / enlightenment / looking for a sword / power / sword of nobility

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Ryshon_Hunsti.lua#L5) \[enlightenment\] · Karanas, enlightenment, brings, seek · directions, greeting, question · variable |
| event\_say · 6 | e.message:findi("enlightenment") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Ryshon_Hunsti.lua#L7) \[sword\] · enlightenment, crafted, looking, noble, sword |
| event\_say · 8 | e.message:findi("looking for a sword") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Ryshon_Hunsti.lua#L9) \[power\] · anything, carries, special, friend, unlike |
| event\_say · 10 | e.message:findi("power") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Ryshon_Hunsti.lua#L11) \[sword of nobility\] · instrument, themselves, fashioned, nobility, together · directions, question |
| event\_say · 12 | e.message:findi("sword of nobility") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Ryshon_Hunsti.lua#L13) Kanthuk, Ogrebane, dwarven, fishing, found, city, i've · request • SummonCursorItem Note to Kanthuk #2416 |

## T03486

**Sera McMannus** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Sera_McMannus.lua)

NPC candidates 12095

**Inputs** · hail / halas / frostbite / ulrich / misla / einhorst / lars / brenzl / junth / wolves of the north / mother

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Sera_McMannus.lua#L3) purchase, gawking, let's, stand, move |
| event\_say · 4 | e.message:findi("halas") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Sera_McMannus.lua#L5) Halas, North, Everfrost, Peaks, barbarians, mighty, among, city, lies · directions |
| event\_say · 6 | e.message:findi("frostbite") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Sera_McMannus.lua#L7) Frostbite, trusty, found, wolf |
| event\_say · 8 | e.message:findi("ulrich") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Sera_McMannus.lua#L9) siblings, brother, oldest |
| event\_say · 10 | e.message:findi("misla") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Sera_McMannus.lua#L11) sister |
| event\_say · 12 | e.message:findi("einhorst") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Sera_McMannus.lua#L13) Halas, father · greeting |
| event\_say · 14 | e.message:findi("lars") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Sera_McMannus.lua#L15) brother |
| event\_say · 16 | e.message:findi("brenzl") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Sera_McMannus.lua#L17) brother, bowyer, maker, fine |
| event\_say · 18 | e.message:findi("junth") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Sera_McMannus.lua#L19) brother |
| event\_say · 20 | e.message:findi("wolves of the north") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Sera_McMannus.lua#L21) Wolves, North, Halas, Clan, Mess, barbarian, mcmannus, warriors, members · directions |
| event\_say · 22 | e.message:findi("mother") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Sera_McMannus.lua#L23) Unfortunately, Einhorst, Helsa, defending, reminded, father, killed, mother · standing |
| event\_signal · 28 | e.signal == 1 | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Sera_McMannus.lua#L29) Antonius, Bayle, tyrant, knew |

## T03487

**Tolony Marle** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Tolony_Marle.lua)

NPC candidates 12162

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Tolony_Marle.lua#L7) Temple, Thunder, paladins, quickest, falling, grains, prove |

## T03488

**Tukk** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Tukk.lua)

NPC candidates 12085

**Inputs** · hail / follower of Karana / blanket / karana bandits

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Tukk.lua#L3) stopping, visitors, acres, fifty, waste |
| event\_say · 4 | e.message:findi("follower of Karana") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Tukk.lua#L5) Karana, Rainkeeper, follower, fertile, plains, keeps |
| event\_say · 6 | e.message:findi("blanket") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Tukk.lua#L7) Karana, blankets, frequent, blanket, deliver, during · request, directions, gratitude · variable |
| event\_say · 8 | e.message:findi("karana bandits") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Tukk.lua#L9) Karana, Within, Temple, Thunder, Qeynos, Cleric, Gehna, Paladin, Chesgard, spectacles, bounties, bandits, operate, bandit |
| event\_trade · 16 | Temple Blankets #12102 | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Tukk.lua#L17) \[Karana bandits\] · Karana, Allow, Qeynos, provisions, protector, bandits, journey, operate · directions, gratitude • Faction Karana Residents #345 5 • Faction Guards of Qeynos #262 1 • Faction Priests of Life #341 1 • Faction Knights of Thunder #280 1 • QuestReward none · XP 2000 · coin math.random(20)c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03489

**Ulrich McMannus** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Ulrich_McMannus.lua)

NPC candidates 12092

**Inputs** · hail / frostbite / searching for the fugitive / tracking prey / halas / junth / misla / einhorst / sera / brenzl / lars / wolves of the north

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Ulrich_McMannus.lua#L3) \[Frostbite\] · Feel, Frostbite, mcmannus, yourself, village, welcome, goods · greeting, trade |
| event\_say · 4 | e.message:findi("frostbite") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Ulrich_McMannus.lua#L5) \[tracking prey\] · Frostbite, tracking, dearest, nothing, trained, danger · warning |
| event\_say · 6 | e.message:findi("searching for the fugitive") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Ulrich_McMannus.lua#L7) \[tracking prey\] · Searching, Frostbite, tracking, someone, likely, plains, search · directions, question |
| event\_say · 8 | e.message:findi("tracking prey") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Ulrich_McMannus.lua#L9) Frostbite, clothing, recently, anyone, obtain, sweaty · directions |
| event\_say · 10 | e.message:findi("halas") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Ulrich_McMannus.lua#L11) Halas, North, Everfrost, Peaks, barbarians, mighty, among, city, lies · directions |
| event\_say · 12 | e.message:findi("junth") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Ulrich_McMannus.lua#L13) brother |
| event\_say · 14 | e.message:findi("misla") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Ulrich_McMannus.lua#L15) sister |
| event\_say · 16 | e.message:findi("einhorst") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Ulrich_McMannus.lua#L17) Halas, father · greeting |
| event\_say · 18 | e.message:findi("sera") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Ulrich_McMannus.lua#L19) youngest, sister, clan |
| event\_say · 20 | e.message:findi("brenzl") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Ulrich_McMannus.lua#L21) brother, bowyer, maker, fine |
| event\_say · 22 | e.message:findi("lars") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Ulrich_McMannus.lua#L23) brother |
| event\_say · 24 | e.message:findi("wolves of the north") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Ulrich_McMannus.lua#L25) Wolves, North, Halas, Clan, Mess, barbarian, mcmannus, warriors, members · directions |

## T03490

**Vilnius the Small** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Vilnius_the_Small.lua)

NPC candidates 12019

**Inputs** · hail / rump / stanos / who.\* you / malka / delayed / job / help

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Vilnius_the_Small.lua#L5) bouncing, bounce, search, can't, hills · question · variable |
| event\_say · 6 | e.message:findi("rump") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Vilnius_the_Small.lua#L7) Shall, pleasure, oblige, start, left, side · question • attack player.Name |
| event\_say · 9 | e.message:findi("stanos") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Vilnius_the_Small.lua#L10) question, answer, least |
| event\_say · 11 | e.message:findi("who.\* you") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Vilnius_the_Small.lua#L12) Vilnius, Facilitator, Though, facilitate, blessing, somebody, arrange, delayed |
| event\_say · 13 | e.message:findi("malka") | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Vilnius_the_Small.lua#L14) Malka, Rale, Qeynos, overdue, thieves, trouble, afraid, blade |
| event\_say · 15 | e.message:findi("delayed") | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Vilnius_the_Small.lua#L16) beginning, completed, happened, delayed, missing |
| event\_say · 17 | e.message:findi("job") | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Vilnius_the_Small.lua#L18) Frogloks, Karg, Painbringer, Fleshripper, collector, valuable, distant, kobolds, matched · request, trade, question |
| event\_say · 19 | e.message:findi("help") | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Vilnius_the_Small.lua#L20) Qeynos, Malka, Willing, Circle, Unseen, Hands, Wonderful, Send, Facilitate, appreciate, enthusiasm, business, happened, deliver · request, directions, gratitude, question |
| event\_trade · - | — | [L26 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Vilnius_the_Small.lua#L26) impatiently, expecting, looks |
| event\_trade · 28 | Stanos' Pouch #28014 | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Vilnius_the_Small.lua#L29) Malka, acquisition, meantime, expert, indeed, hard · directions, question • QuestReward none · XP 1500 · coin 0c 0s 0g 0p |
| event\_trade · 31 | Fleshripper #5411 + Painbringer #5410 + A Mithril Two-Handed Sword #5401 + A Gigantic Zweihander #5308 | [L32 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Vilnius_the_Small.lua#L32) Malka, Right, Robe, Ishva, Shining, Metallic, Oracle, Kedge, Rokyl, collection, extracted, oversized, business, inserted · request, trade • QuestReward Jagged Diamond Dagger #7506 · XP 3000 · coin 0c 0s 100g 20p |
| event\_trade · 34 | Robe of the Ishva #1357 + Robe of the Kedge #1253 + Robe of the Oracle #1354 + Shining Metallic Robes #1360 | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Vilnius_the_Small.lua#L35) Malka, Eyerazzia, Martune, Rapier, Burning, collector, balanced, another, decided, rapiers · variable • QuestReward Cazic Quill #7505 · XP 3000 · coin 0c 0s 200g 15p |
| event\_trade · 37 | Burning Rapier #7041 + Martune Rapier #7509 + Eyerazzia #7508 + Well-Balanced Rapier #7020 | [L38 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Vilnius_the_Small.lua#L38) Stanos, Herkanor, Anson, Highpass, professional, guarantee, secretive, pleasure, supposed · request, trade, question · variable • QuestReward Stanos' Pouch #28014 · XP 3000 · coin 0c 0s 300g 10p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03491

**Yiz Pon** · say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Yiz_Pon.lua)

NPC candidates 12006

**Inputs** · hail / skull / beasts / hyrill \| freeport

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Yiz_Pon.lua#L5) \[beasts / skull\] · Argh, beasts, pursue, skull, gave, soon · directions |
| event\_say · 6 | e.message:findi("skull") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Yiz_Pon.lua#L7) \[beasts\] · Wun, Toque, location, learned, beasts, found, skull |
| event\_say · 8 | e.message:findi("beasts") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Yiz_Pon.lua#L9) \[Hyrill / Freeport\] · Hyrill, Freeport, Ugh, brother, staying, moving, keep, left · request • SummonCursorItem Torn Parchment #18010 • AddToHateList eq.get\_entity\_list():GetMobByNpcTypeID(12006), 1 • unique\_spawn a\_Splitpaw\_assassin · 12005, 0, 0, -15467, 1118, 21, 0 • set\_timer "assassin", 60000 |
| event\_say · 13 | e.message:findi("hyrill") or e.message:findi("freeport") | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Yiz_Pon.lua#L14) moving, keep |
| event\_timer · 19 | e.timer == "assassin" | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Yiz_Pon.lua#L21) Leave, Commonlands, friends, avenge · hunt, standing • stop\_timer "assassin" • depop\_with\_timer |
| event\_combat · 27 | e.joined and eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(12005) | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Yiz_Pon.lua#L28) Splitpaw, escape, claws • [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/qey2hh1/Yiz_Pon.lua#L29) meeeeeee, found |

