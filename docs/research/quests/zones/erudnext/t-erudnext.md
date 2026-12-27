# Erudin · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a diseased shark](#t00835) · [Beth Breadmaker](#t00786) · [Breya Nostulia](#t00787) · [Camin](#t00788) · [Cipse Tospyr](#t00789) · [Collier](#t00790) · [Depnar Bulrious](#t00791) · [Dleria Mausrel](#t00792) · [Galbasi Weaver](#t00793) · [Gans Paust](#t00794) · [Geoard Bluehawk](#t00795) · [Golden Maiden](#t00796) · [Helia BlueHawk](#t00797) · [Illithi Nollith](#t00798) · [Jras Solsier](#t00799) · [Laoni Reista](#t00800) · [Leraena Shelyrak](#t00801) · [Lumi Stergnon](#t00802) · [Nolusia Finharn](#t00803) · [Phloatin Highbrow](#t00804) · [player](#t00836) · [Raine Beteria](#t00805) · [Rarnan Lapice](#t00806) · [Reklon Gnallen](#t00807) · [Reko Saltamer](#t00808) · [Sabrina](#t00809) · [Sea King](#t00810) · [Sentinel Adrial](#t00811) · [Sentinel Aegeo](#t00812) · [Sentinel Belario](#t00813) · [Sentinel Cymbelin](#t00814) · [Sentinel Demitri](#t00815) · [Sentinel Gressio](#t00816) · [Sentinel Malvol](#t00817) · [Sentinel Mercutil](#t00818) · [Sentinel Phylos](#t00819) · [Sentinel Polix](#t00820) · [Sentinel Silvis](#t00821) · [Sentinel Tybal](#t00822) · [Sentinel Ursulo](#t00823) · [Sentinel Venci](#t00824) · [Sinnkin Highbrow](#t00825) · [Soulbinder Altira Mamar](#t00826) · [Stofo Olan](#t00827) · [Tiam Khonsir](#t00828) · [Ticar Lorestring](#t00829) · [Tol Nicelot](#t00830) · [Tomekeeper Danl](#t00831) · [Vynon Estaliun](#t00832) · [Weligon Steelherder](#t00833) · [Weltria Ostriss](#t00834)

## T00835

**a diseased shark** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/a_diseased_shark.lua)

NPC candidates 24120

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 a\_young\_shark · 24121, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_death\_complete · - | — | spawn2 a\_young\_shark · 24121, 0, 0, NPC.X+10, NPC.Y+10, NPC.Z, NPC.Heading |
| event\_death\_complete · - | — | spawn2 a\_young\_shark · 24121, 0, 0, NPC.X-10, NPC.Y-10, NPC.Z, NPC.Heading |

## T00786

**Beth Breadmaker** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Beth_Breadmaker.lua)

NPC candidates 24059

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Beth_Breadmaker.lua#L3) You'll, stocked, fully, goods, happy, usual · greeting · variable |
| event\_trade · 10 | Full Muffin Crate #1839 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Beth_Breadmaker.lua#L11) business, sometime, exactly, looking, trouble · trade, standing • Faction Merchants of Erudin #289 2 • Faction High Council of Erudin #266 1 • Faction High Guard of Erudin #267 1 • QuestReward gold math.random(5,8) · exp 500 |
| event\_trade · 16 | Bag of Bread Loaves #1838 | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Beth_Breadmaker.lua#L17) wonderful, expenses, deepest, covers, making · directions, gratitude • Faction Merchants of Erudin #289 4 • Faction High Council of Erudin #266 3 • Faction High Guard of Erudin #267 3 • QuestReward gold math.random(5,8) · platinum math.random(1,2) · exp 500 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00787

**Breya Nostulia** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Breya_Nostulia.lua)

NPC candidates 24055

**Inputs** · hail / tiam sent me \| instrument \| other item / tiam sent me / instrument / other item

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Breya_Nostulia.lua#L3) Odus, meditation, distance, greeting, mainland, tropical |
| event\_say · 4>5>6 | e.message:findi("tiam sent me") or e.message:findi("instrument") or e.message:findi("other item") → player:GetFaction(NPC) \< 5 → e.message:findi("tiam sent me") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Breya_Nostulia.lua#L7) Seems, While, eradicating, instruments, completely, primitive, ability · hunt, directions |
| event\_say · 4>5>8 | e.message:findi("tiam sent me") or e.message:findi("instrument") or e.message:findi("other item") → player:GetFaction(NPC) \< 5 → e.message:findi("instrument") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Breya_Nostulia.lua#L9) importance, materials, medicine, allowed, greater · directions |
| event\_say · 4>5>10 | e.message:findi("tiam sent me") or e.message:findi("instrument") or e.message:findi("other item") → player:GetFaction(NPC) \< 5 → e.message:findi("other item") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Breya_Nostulia.lua#L11) intelligence, diviner's, diagnose, medicine, rewarded · request |
| event\_say · 4>13 | e.message:findi("tiam sent me") or e.message:findi("instrument") or e.message:findi("other item") → player:GetFaction(NPC) == 5 | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Breya_Nostulia.lua#L14) dedication, discuss, matters, cause, prove |
| event\_say · 4>15 | e.message:findi("tiam sent me") or e.message:findi("instrument") or e.message:findi("other item") → otherwise | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Breya_Nostulia.lua#L16) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_trade · 25 | player:GetFaction(NPC) \< 5 and Kobold Shaman's Pouch #17056 + Diviner's Bowl #1766 | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Breya_Nostulia.lua#L26) Leggings, Midnight, Sea, Wear, Ocean, Lord, Gans, interested, victorious, brother, feeling, further · request, gratitude · variable • Faction Deepwater Knights #242 25 • Faction High Council of Erudin #266 3 • Faction Heretics #265 -3 • QuestReward Midnight Sea Mail Leggings #1762 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00788

**Camin** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Camin.lua)

NPC candidates 24004

**Inputs** · hail / What are you searching for

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Camin.lua#L3) standing |
| event\_say · 4 | e.message:findi("What are you searching for") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Camin.lua#L5) researched, knowledge, acquired, cheaply, finance |
| event\_trade · 13 | Note to Camin #18088 | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Camin.lua#L14) Solomen, knowledge, wealth, hear · question • QuestReward none · XP 500 · coin 0c 0s 0g 0p • set\_global "wizepic", "1", 0, "D30" |
| event\_trade · 17 | Ro's Breath #14330 |  |
| event\_trade · 17>18 | Ro's Breath #14330 → qglobals\["wizepic"\] == "2" | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Camin.lua#L19) Arantir, Karondor, Maybe, Arantir's, Location, interesting, person, clue, i've, it's · request • Faction Truespirit #404 10 • QuestReward Ro's Breath #14331 · XP 10000 · coin 0c 0s 0g 0p • delete\_global "wizepic" |
| event\_trade · 17>23 | Ro's Breath #14330 → otherwise | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Camin.lua#L24) item · variable • QuestReward Ro's Breath #14330 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 27>28 | platinum 1000 → qglobals\["wizepic"\] == "1" | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Camin.lua#L29) Solusek, Arantir, Karondor, Anyway, exceptional, willingness, considered, specialize, assuredly · request, directions • Faction Truespirit #404 10 • QuestReward none · XP 500 · coin 0c 0s 0g 0p • set\_global "wizepic", "2", 0, "D30" |
| event\_trade · 27>33 | platinum 1000 → otherwise | [L34 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Camin.lua#L34) item · variable • GiveCash 0, 0, 0, 1000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00789

**Cipse Tospyr** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Cipse_Tospyr.lua)

NPC candidates 24046

**Inputs** · hail / bind wounds / cure disease / cure poison

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Cipse_Tospyr.lua#L3) \[bind wounds / cure disease / cure poison\] · Temple, Divine, Light, Quellious, resident, disease, require, welcome, healer · greeting · variable |
| event\_say · 4 | e.message:findi("bind wounds") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Cipse_Tospyr.lua#L5) Temple, Divine, Light, requires, perform, pleased, service, tribute · trade |
| event\_say · 6 | e.message:findi("cure disease") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Cipse_Tospyr.lua#L7) donation, nothing, offered, malady, memory · trade |
| event\_say · 8 | e.message:findi("cure poison") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Cipse_Tospyr.lua#L9) tribute, three, toxin, body, cast · trade |
| event\_trade · 16 | gold 4 | CastSpell 12, player.ID |
| event\_trade · 18 | gold 3 | CastSpell 203, player.ID |
| event\_trade · 20 | gold 2 | CastSpell 213, player.ID |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00790

**Collier** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Collier.lua)

NPC candidates 24102

**Inputs** · hail / proposition / special weapon treatment

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Collier.lua#L3) \[proposition\] · proposition, business, peoples, walking, seeing · question |
| event\_say · 4 | e.message:findi("proposition") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Collier.lua#L5) Norrath, necromancer, employment, alchemist, spikefish, treatment · request, gratitude, conflict |
| event\_say · 6 | e.message:findi("special weapon treatment") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Collier.lua#L7) Bloodclaw, Stiletto, legendary, reproduce, treatment, uncovered, employer |
| event\_trade · 14 | Venomous Spikefish Poison Sac #31828 + Necromancer Blood #22570 + Ancient Venom Sack #6949 + Ancient Snake Fang #6950 | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Collier.lua#L15) Use, Long, Sword, Scimitar, Choose, carefully, substance, treatment, promised, either • QuestReward Thick Caustic Liquid #22571 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00791

**Depnar Bulrious** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Depnar_Bulrious.lua)

NPC candidates 24064

**Inputs** · hail / joined

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Depnar_Bulrious.lua#L3) Peacekeepers, paladins, harmony, visitor, joined, master · greeting, question · variable |
| event\_say · 4 | e.message:findi("joined") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Depnar_Bulrious.lua#L5) Peacekeepers, Quellious, promote, speak, words, part |
| event\_trade · 12 | A tattered note #18726 | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Depnar_Bulrious.lua#L13) Temple, Divine, Light, Master, Bulrious, Quellious, Jras, Solsier, started, welcome, lesson, spread, guild · directions, greeting • Faction Peace Keepers #298 100 • Faction High Council of Erudin #266 25 • Faction Heretics #265 -25 • QuestReward Faded Silver Tunic\* #13546 · XP 20 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00792

**Dleria Mausrel** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Dleria_Mausrel.lua)

NPC candidates 24050

**Inputs** · Hail / new priest \| protect the depth \| convert fishermen in qeynos / new priest / protect the depth / convert fishermen in qeynos

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Dleria_Mausrel.lua#L3) \[new priest\] · Deepwater, Temple, Prexus, presence, smiling, appear, priest, within · greeting |
| event\_say · 4>5>6 | e.message:findi("new priest") or e.message:findi("protect the depth") or e.message:findi("convert fishermen in qeynos") → player:GetFactionValue(NPC) \>= 100 → e.message:findi("new priest") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Dleria_Mausrel.lua#L7) \[convert fishermen in Qeynos / protect the depths\] · Qeynos, requesting, fishermen, suspected, training, convert |
| event\_say · 4>5>8 | e.message:findi("new priest") or e.message:findi("protect the depth") or e.message:findi("convert fishermen in qeynos") → player:GetFactionValue(NPC) \>= 100 → e.message:findi("protect the depth") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Dleria_Mausrel.lua#L9) Erud's, Crossing, Destroy, Ocean, Lord, Fill, Prexus, inhabiting, combine, rotting, zombies, depths · request, hunt, directions • SummonCursorItem Empty Bag #17939 |
| event\_say · 4>5>11 | e.message:findi("new priest") or e.message:findi("protect the depth") or e.message:findi("convert fishermen in qeynos") → player:GetFactionValue(NPC) \>= 100 → e.message:findi("convert fishermen in qeynos") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Dleria_Mausrel.lua#L12) Qeynos, Ask, Prexus, blessing, rewarded, convert, journey, willing · request, directions, question |
| event\_say · 4>14 | e.message:findi("new priest") or e.message:findi("protect the depth") or e.message:findi("convert fishermen in qeynos") → player:GetFactionValue(NPC) \>= 0 | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Dleria_Mausrel.lua#L15) Deepwater, Knights, dislike, accept, reason, cause, truly |
| event\_say · 4>16 | e.message:findi("new priest") or e.message:findi("protect the depth") or e.message:findi("convert fishermen in qeynos") → otherwise | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Dleria_Mausrel.lua#L17) Deepwater, Knights, leave, best, vile, ways · standing |
| event\_trade · 25 | player:GetFactionValue(NPC) \>= 100 and Snapped Pole #13922 | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Dleria_Mausrel.lua#L26) Soon, Ocean, Lord, continue, training, yourself, distant, sitting · gratitude • Faction Deepwater Knights #242 5 • Faction High Council of Erudin #266 1 • Faction Heretics #265 -1 • QuestReward pool Raw-hide Sleeves #2144 \| Raw-hide Gloves #2146 \| Raw-hide Leggings #2147 \| Backpack #17005 · XP 2000 · coin 0c math.random(20)s math.random(10)g 0p |
| event\_trade · 32 | player:GetFactionValue(NPC) \>= 100 and Bag of Zombie Flesh #13880 | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Dleria_Mausrel.lua#L33) Peeuww, Prexus, Soon, certainly, advance, dangers, greater, lurking · gratitude • Faction Deepwater Knights #242 10 • Faction High Council of Erudin #266 1 • Faction Heretics #265 -1 • QuestReward pool Raw-hide Sleeves #2144 \| Raw-hide Gloves #2146 \| Raw-hide Leggings #2147 \| Backpack #17005 \| Spell: True North #15205 \| Spell: Cure Poison #15203 \| Spell: Divine Aura #15207 \| Spell: Flash of Light #15201 \| Spell: Lull #15208 \| Spell: Spook the Dead #15209 · XP 5000 · coin 0c math.random(20)s math.random(10)g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00793

**Galbasi Weaver** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Galbasi_Weaver.lua)

NPC candidates 24075

**Inputs** · hail / woven platinum / method / infused silk / celestial temper / steelweave / special thread

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Galbasi_Weaver.lua#L3) \[Woven Platinum / Steelweave\] · Galbasi, Woven, Platinum, Steelweave, hand-made, armors, gently, number, peruse · trade, question · variable |
| event\_say · 4 | e.message:findi("woven platinum") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Galbasi_Weaver.lua#L5) \[method\] · Woven, Galbasi, harder-wearing, hard-wearing, protective, clothing, compound · trade, question |
| event\_say · 6 | e.message:findi("method") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Galbasi_Weaver.lua#L7) \[infused silk\] · Galbasi, Erudite, Sewing, Kit, embroidering, enchanted, platinum, smithing, curious · trade |
| event\_say · 8 | e.message:findi("infused silk") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Galbasi_Weaver.lua#L9) \[celestial temper\] · Terrorantula, Silk, Simply, construction, appropriate, celestial, actually, measure |
| event\_say · 10 | e.message:findi("celestial temper") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Galbasi_Weaver.lua#L11) Galbasi's, encountered, attempting, dissolved, speculate, compound · trade |
| event\_say · 12 | e.message:findi("steelweave") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Galbasi_Weaver.lua#L13) \[special thread / infused silk\] · Steelweave, Erudite, embroidering, swatches, infused, lengths, pattern |
| event\_say · 14 | e.message:findi("special thread") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Galbasi_Weaver.lua#L15) Erudin, Forge, temperature, enchanted, performed, purposes, required · trade |

## T00794

**Gans Paust** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Gans_Paust.lua)

NPC candidates 24063

**Inputs** · hail / your brother / check on him

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= 0 | [L4 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Gans_Paust.lua#L4) Prexus, fishermen, hurriedly, plentiful, religious, blessing · question |
| event\_say · 2>5 | e.message:findi("hail") → otherwise | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Gans_Paust.lua#L6) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 8>9 | e.message:findi("your brother") → player:GetFactionValue(NPC) \>= 0 | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Gans_Paust.lua#L10) \[check on him\] · Breya, wellbeing, progress, brother, someone, assume · directions, question |
| event\_say · 8>11 | e.message:findi("your brother") → otherwise | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Gans_Paust.lua#L12) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 14>15 | e.message:findi("check on him") → player:GetFactionValue(NPC) \>= 100 | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Gans_Paust.lua#L16) Erud's, Crossing, Yelesom, Deepwater, Knight, knowledgeable, geologists, happened, people's, fitting · request, gratitude · variable • SummonCursorItem Gans's note to Yelesom #18173 |
| event\_say · 14>18 | e.message:findi("check on him") → player:GetFactionValue(NPC) \>= 0 | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Gans_Paust.lua#L19) dedication, discuss, matters, cause, prove |
| event\_say · 14>20 | e.message:findi("check on him") → otherwise | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Gans_Paust.lua#L21) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_trade · 29 | A tattered note #18724 | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Gans_Paust.lua#L30) You'll, Deepwater, Knights, Dleria, addition, started, studies, welcome, friend · greeting • Faction Deepwater Knights #242 100 • Faction High Council of Erudin #266 15 • Faction Heretics #265 -15 • QuestReward Old Blue Tunic\* #13544 · XP 20 · coin 0c 0s 0g 0p |
| event\_trade · 35 | player:GetFactionValue(NPC) \>= 100 and Yelesom's Reports #1771 | [L36 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Gans_Paust.lua#L36) Ahhh, Sleeves, Midnight, Sea, redemption, glorious, despite, protect, effort · gratitude · variable • Faction Deepwater Knights #242 25 • Faction High Council of Erudin #266 3 • Faction Heretics #265 -3 • QuestReward Midnight Sea Mail Sleeves #1763 · XP 2500 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00795

**Geoard Bluehawk** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Geoard_Bluehawk.lua)

NPC candidates 24068

**Inputs** · hail / about a Erud's Tonic / have some Erud's Tonic / Vasty Deep

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Geoard_Bluehawk.lua#L3) adventurer, battling, yourself, beasts, months · greeting |
| event\_say · 4 | e.message:findi("about a Erud's Tonic") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Geoard_Bluehawk.lua#L5) Long, Erud, Kaladim, Erud's, Tonic, Unfortunately, Vasty, Deep, Erudites, non-erudites, adventuring, diminished, indulgence, awareness |
| event\_say · 6 | e.message:findi("have some Erud's Tonic") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Geoard_Bluehawk.lua#L7) Erud's, Tonic, prohibited, provision, travelers, sale • signal Phloatin\_Highbrow · 24039, 1 |
| event\_say · 9 | e.message:findi("Vasty Deep") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Geoard_Bluehawk.lua#L10) Vasty, Deep, Odus, Norrath, High, Council, converted, outsiders, contains, located, magical |

## T00796

**Golden Maiden** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Golden_Maiden.lua)

NPC candidates 773

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_waypoint\_arrive · 13 | e.wp == 7 | signal Sabrina · 24056, 1 |
| event\_waypoint\_arrive · 15 | e.wp == 8 | signal Sabrina · 24056, 2 • signal Reko\_Saltamer · 24085, 1 |
| event\_waypoint\_arrive · 18 | e.wp == 10 | spawn\_condition "erudnext", 1, 0 • spawn\_condition "erudnext", 2, 0 |
| callback 23 · 18 | e.wp == 10 | Signal 2 |
| callback 35 · 18 | e.wp == 10 | MovePC 98, 2337, 418, -22, 513 |

## T00797

**Helia BlueHawk** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Helia_BlueHawk.lua)

NPC candidates 24067

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Helia_BlueHawk.lua#L3) Qeynos, adventurer, thirsty, boat, ride · greeting • signal Phloatin\_Highbrow · 24039, 2 |
| event\_signal · - | — | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Helia_BlueHawk.lua#L9) Pipe, Phloatin, Treat, clientele, respect, down |

## T00798

**Illithi Nollith** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Illithi_Nollith.lua)

NPC candidates 24036

**Inputs** · hail / testament of vanear

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Illithi_Nollith.lua#L3) Shhhh, Library, Erudin, patrons, respect, welcome, softly, speak · greeting · variable |
| event\_say · 4 | e.message:findi("testament of vanear") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Illithi_Nollith.lua#L5) Testament, Vanear, Moodoro, Erudite, Tol, Nicelot, executed, upstairs, believe, checked, forever · question |

## T00799

**Jras Solsier** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Jras_Solsier.lua)

NPC candidates 24043

**Inputs** · hail / protect the peace \| catch the poachers / protect the peace / catch the poachers

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Jras_Solsier.lua#L3) \[protect the peace\] · Temple, Divine, Light, Peacekeepers, Quellious, followers, paladin, protect, showing, welcome · greeting |
| event\_say · 4>5>6 | e.message:findi("protect the peace") or e.message:findi("catch the poachers") → player:GetFactionValue(NPC) \>= 100 → e.message:findi("protect the peace") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Jras_Solsier.lua#L7) \[catch the poachers\] · Toxxulia, Forest, disturbance, turbulence, creatures, skeptical, decision · question |
| event\_say · 4>5>8 | e.message:findi("protect the peace") or e.message:findi("catch the poachers") → player:GetFactionValue(NPC) \>= 100 → e.message:findi("catch the poachers") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Jras_Solsier.lua#L9) Toxxulia, Forest, Odus, tranquility, outsiders, balanced, infidels, poachers · request, directions |
| event\_say · 4>11 | e.message:findi("protect the peace") or e.message:findi("catch the poachers") → player:GetFactionValue(NPC) \>= 0 | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Jras_Solsier.lua#L12) Peacekeepers, yourself, discuss, temple, things, prove |
| event\_say · 4>13 | e.message:findi("protect the peace") or e.message:findi("catch the poachers") → otherwise | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Jras_Solsier.lua#L14) Leave, Peacekeepers, Temple, Divine, Light, friend, sight · standing |
| event\_trade · 22 | player:GetFactionValue(NPC) \>= 100 and Poacher's Head #13825 | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Jras_Solsier.lua#L23) Surely, pertaining, preserved, evidence, infidels, poachers · directions • Faction Peace Keepers #298 5 • Faction High Council of Erudin #266 1 • Faction Heretics #265 -1 • QuestReward pool Copper Band #10004 \| Small Lantern #13003 \| Malachite #10015 \| Rusty Spear #7009 · XP 3000 · coin 0c math.random(10)s math.random(5)g 0p |
| event\_trade · 29 | player:GetFactionValue(NPC) \>= 100 and Barbarian Head #13913 | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Jras_Solsier.lua#L30) Quellious, favorably, church, peace, done • Faction Peace Keepers #298 10 • Faction High Council of Erudin #266 2 • Faction Heretics #265 -2 • QuestReward pool Spell: Courage #15202 \| Spell: Holy Armor #15011 · XP 5000 · coin 0c math.random(10)s math.random(5)g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00800

**Laoni Reista** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Laoni_Reista.lua)

NPC candidates 24054

**Inputs** · hail / new knight / assist.\* cleansing.\* ocean

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Laoni_Reista.lua#L3) \[new knight\] · Deepwater, acquaintance, knights, seeking, knight, known · variable |
| event\_say · 4>5 | e.message:findi("new knight") → player:GetFactionValue(NPC) \>= 100 | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Laoni_Reista.lua#L6) \[assist with the cleansing of the ocean\] · Within, cleansing, swordfish, bravery, willing, assist · conflict, question |
| event\_say · 4>7 | e.message:findi("new knight") → player:GetFactionValue(NPC) \>= 0 | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Laoni_Reista.lua#L8) Deepwater, Knights, dislike, accept, reason, cause, truly |
| event\_say · 4>9 | e.message:findi("new knight") → otherwise | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Laoni_Reista.lua#L10) Deepwater, Knights, leave, best, vile, ways · standing |
| event\_say · 12>13 | e.message:findi("assist.\* cleansing.\* ocean") → player:GetFactionValue(NPC) \>= 100 | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Laoni_Reista.lua#L14) Qeynos, Vasty, Deep, Odus, involvement, attempting, swimmers, valuable, qeynos' · request, directions |
| event\_say · 12>15 | e.message:findi("assist.\* cleansing.\* ocean") → player:GetFactionValue(NPC) \>= 0 | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Laoni_Reista.lua#L16) Deepwater, Knights, dislike, accept, reason, cause, truly |
| event\_say · 12>17 | e.message:findi("assist.\* cleansing.\* ocean") → otherwise | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Laoni_Reista.lua#L18) Deepwater, Knights, leave, best, vile, ways · standing |
| event\_trade · 26 | player:GetFactionValue(NPC) \>= 100 and A Nicked Coin #13881 | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Laoni_Reista.lua#L27) Prexus, involvement, addition, swimmers, better, reward · request, gratitude • Faction Deepwater Knights #242 10 • Faction High Council of Erudin #266 1 • Faction Heretics #265 -1 • QuestReward none · XP 2000 · coin math.random(10)c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00801

**Leraena Shelyrak** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Leraena_Shelyrak.lua)

NPC candidates 24081

**Inputs** · hail / guild coin / kobold shaman \| slay \| powerful \| greater kobold / kobold shaman / slay / powerful / greater kobold / ready to advance

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | eq.is\_the\_scars\_of\_velious\_enabled() → e.message:findi("hail") | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Leraena_Shelyrak.lua#L4) \[kobold shamans\] · Leraena, Shelyrak, Temple, Divine, Light, Inside, Introduce, Together, priestesses, disruptive, influences, overseer, paladins · directions, greeting |
| event\_say · 2>5>6 | eq.is\_the\_scars\_of\_velious\_enabled() → e.message:findi("guild coin") → player:GetFactionValue(NPC) \>= 100 | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Leraena_Shelyrak.lua#L7) Remember, currency, course, form • SummonCursorItem Peacekeeper Token #13989 |
| event\_say · 2>5>9 | eq.is\_the\_scars\_of\_velious\_enabled() → e.message:findi("guild coin") → player:GetFactionValue(NPC) \>= 0 | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Leraena_Shelyrak.lua#L10) Peacekeepers, yourself, discuss, temple, things, prove |
| event\_say · 2>5>11 | eq.is\_the\_scars\_of\_velious\_enabled() → e.message:findi("guild coin") → otherwise | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Leraena_Shelyrak.lua#L12) Leave, Peacekeepers, Temple, Divine, Light, friend, sight · standing |
| event\_say · 2>14>15>16 | eq.is\_the\_scars\_of\_velious\_enabled() → e.message:findi("kobold shaman") or e.message:findi("slay") or e.message:findi("powerful") or e.message:findi("greater kobold") → player:GetFactionValue(NPC) \>= 100 → e.message:findi("kobold shaman") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Leraena_Shelyrak.lua#L17) \[slay the kobold shaman\] · Since, primitive, compared, superior, ability, granted · hunt |
| event\_say · 2>14>15>18 | eq.is\_the\_scars\_of\_velious\_enabled() → e.message:findi("kobold shaman") or e.message:findi("slay") or e.message:findi("powerful") or e.message:findi("greater kobold") → player:GetFactionValue(NPC) \>= 100 → e.message:findi("slay") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Leraena_Shelyrak.lua#L19) Toxxulia, Cut, require, shamans, kobold, return, temple · request, directions |
| event\_say · 2>14>15>20 | eq.is\_the\_scars\_of\_velious\_enabled() → e.message:findi("kobold shaman") or e.message:findi("slay") or e.message:findi("powerful") or e.message:findi("greater kobold") → player:GetFactionValue(NPC) \>= 100 → e.message:findi("powerful") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Leraena_Shelyrak.lua#L21) necklaces, obviously, ability, collect, greater · request • SummonCursorItem Small Embroidered Sack #17090 |
| event\_say · 2>14>15>23 | eq.is\_the\_scars\_of\_velious\_enabled() → e.message:findi("kobold shaman") or e.message:findi("slay") or e.message:findi("powerful") or e.message:findi("greater kobold") → player:GetFactionValue(NPC) \>= 100 → e.message:findi("greater kobold") | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Leraena_Shelyrak.lua#L24) Warrens, Place, Quellious, influence, initiate, blessed, greater, kobolds · request • SummonCursorItem Small Embroidered Sack #17090 |
| event\_say · 2>14>27 | eq.is\_the\_scars\_of\_velious\_enabled() → e.message:findi("kobold shaman") or e.message:findi("slay") or e.message:findi("powerful") or e.message:findi("greater kobold") → player:GetFactionValue(NPC) \>= 0 | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Leraena_Shelyrak.lua#L28) Peacekeepers, yourself, discuss, temple, things, prove |
| event\_say · 2>14>29 | eq.is\_the\_scars\_of\_velious\_enabled() → e.message:findi("kobold shaman") or e.message:findi("slay") or e.message:findi("powerful") or e.message:findi("greater kobold") → otherwise | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Leraena_Shelyrak.lua#L30) Leave, Peacekeepers, Temple, Divine, Light, friend, sight · standing |
| event\_say · 2>32 | eq.is\_the\_scars\_of\_velious\_enabled() → e.message:findi("ready to advance") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Leraena_Shelyrak.lua#L33) Kobolds, Warrens, High, Shaman, reasoning, devotion, beloved, shamans, ceases · request |
| event\_say · 35>36 | otherwise → e.message:findi("hail") | [L37 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Leraena_Shelyrak.lua#L37) Leraena, Shelyrak, Temple, Divine, Light, Inside, Introduce, priestesses, overseer, paladins, yourself, priests · directions, greeting |
| event\_say · 35>38>39 | otherwise → e.message:findi("guild coin") → player:GetFactionValue(NPC) \>= 100 | [L40 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Leraena_Shelyrak.lua#L40) Remember, currency, course, form • SummonCursorItem Peacekeeper Token #13989 |
| event\_say · 35>38>42 | otherwise → e.message:findi("guild coin") → player:GetFactionValue(NPC) \>= 0 | [L43 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Leraena_Shelyrak.lua#L43) Peacekeepers, yourself, discuss, temple, things, prove |
| event\_say · 35>38>44 | otherwise → e.message:findi("guild coin") → otherwise | [L45 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Leraena_Shelyrak.lua#L45) Leave, Peacekeepers, Temple, Divine, Light, friend, sight · standing |
| event\_trade · - | — | [L53 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Leraena_Shelyrak.lua#L53) Rolfron, Zek, Quellious, translations, hieroglyph, disciple, doctrine, require |
| event\_trade · - | — | [L54 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Leraena_Shelyrak.lua#L54) instructed, return, three, paws · request |
| event\_trade · 56 | A tattered note #18723 | [L57 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Leraena_Shelyrak.lua#L57) Temple, Divine, Light, Serve, Quellious, Lumi, Stergnon, welcome, guild, tunic, task · greeting • Faction Peace Keepers #298 100 • Faction High Council of Erudin #266 25 • Faction Heretics #265 -25 • QuestReward Faded Silver Tunic\* #13546 · XP 20 · coin 0c 0s 0g 0p |
| event\_trade · 63 | player:GetFaction(NPC) \< 5 and Odd Cold Iron Necklace #14585 | [L64 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Leraena_Shelyrak.lua#L64) Erudin, Freeport, Glyssa, Sonshaw, Disciple, Symbol, Quellious, documentation, knowledgeable, hieroglyphic, shamanistic, discovered · request • QuestReward Sealed Parchment #1772 + Odd Cold Iron Necklace #14585 |
| event\_trade · 66 | rolled up strip of cloth #2049 | [L67 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Leraena_Shelyrak.lua#L67) Stonebrunt, Mountains, Erudin, High, Council, immediately, important, alliance, services, indeed · gratitude • Faction Peace Keepers #298 2 • Faction High Council of Erudin #266 1 • Faction Heretics #265 -1 • QuestReward none · XP 1000 · coin math.random(10)c math.random(5)s 0g 0p |
| event\_trade · 73 | player:GetFaction(NPC) \< 5 and Embroidered Bag of Bone Necklaces #14582 | [L74 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Leraena_Shelyrak.lua#L74) \[greater kobold shaman\] · Initiate, Symbol, Quellious, unfamiliar, hindering, necklaces, markings, greater · request • Faction Peace Keepers #298 25 • Faction High Council of Erudin #266 6 • Faction Heretics #265 -6 • QuestReward Initiate Symbol of Quellious #1564 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · 80 | player:GetFaction(NPC) \< 5 and Odd Kobold Paw #13883 + Odd Kobold Paw #13883 + Odd Kobold Paw #13883 | [L81 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Leraena_Shelyrak.lua#L81) \[more powerful kobold shamen\] · Fine, Unfortunatly, Continue, Quellious, underlings, powerful, recently, another, learned · gratitude • Faction Peace Keepers #298 20 • Faction High Council of Erudin #266 5 • Faction Heretics #265 -5 • QuestReward pool Spell: Cure Disease #15213 \| Spell: Holy Armor #15011 \| Spell: Cure Blindness #15212 \| Spell: Gate #15036 \| Spell: Stun #15216 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · 87 | player:GetFaction(NPC) \< 5 and Embroidered Bag of Bronze Symbols #14583 + Initiate Symbol of Quellious #1564 | [L89 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Leraena_Shelyrak.lua#L89) \[ready to advance\] · Disciple, Tranquil, commendable, devotions, advance, another, service · request • Faction Peace Keepers #298 30 • Faction High Council of Erudin #266 7 • Faction Heretics #265 -7 • QuestReward Disciple Symbol of Quellious #1565 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · 94 | player:GetFaction(NPC) \< 5 and Hieroglyph Translations #1780 + An encrypted document #1781 + Disciple Symbol of Quellious #1565 | [L95 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Leraena_Shelyrak.lua#L95) Regent, Peacekeepers, information, hopefully, disciple, kobolds', religion • Faction Peace Keepers #298 70 • Faction High Council of Erudin #266 17 • Faction Heretics #265 -17 • QuestReward Regent Symbol of Quellious #1566 · XP 2000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00802

**Lumi Stergnon** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Lumi_Stergnon.lua)

NPC candidates 24047

**Inputs** · hail / new acolyte of peace \| retrieve the peacekeeper staffs \| battle the undead \| important missions \| track down the staff / new acolyte of peace / retrieve the Peacekeeper staffs / battle the undead / important missions / track down the staff / here to pay homage

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Lumi_Stergnon.lua#L5) \[new acolyte of peace / here to pay homage\] · Peace, tranquility, acolyte, homage, child · trade, question · variable |
| event\_say · 6>7>8 | e.message:findi("new acolyte of peace") or e.message:findi("retrieve the peacekeeper staffs") or e.message:findi("battle the undead") or e.message:findi("important missions") or e.message:findi("track down the staff") → player:GetFactionValue(NPC) \>= 100 → e.message:findi("new acolyte of peace") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Lumi_Stergnon.lua#L9) \[Retrieve the Peacekeeper staffs / battle the undead\] · Quellious, Which, Retrieve, Peacekeeper, members, ranking, battle, duties, higher · question |
| event\_say · 6>7>10 | e.message:findi("new acolyte of peace") or e.message:findi("retrieve the peacekeeper staffs") or e.message:findi("battle the undead") or e.message:findi("important missions") or e.message:findi("track down the staff") → player:GetFactionValue(NPC) \>= 100 → e.message:findi("retrieve the Peacekeeper staffs") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Lumi_Stergnon.lua#L11) Toxxulia, Forest, Emil, Parsini, woodworker, returned, temple, staff, note · request • SummonCursorItem a sealed letter #18833 |
| event\_say · 6>7>13 | e.message:findi("new acolyte of peace") or e.message:findi("retrieve the peacekeeper staffs") or e.message:findi("battle the undead") or e.message:findi("important missions") or e.message:findi("track down the staff") → player:GetFactionValue(NPC) \>= 100 → e.message:findi("battle the undead") | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Lumi_Stergnon.lua#L14) Toxxulia, Forest, Quellious, quellious', creatures, sightings, combined, increase · request • SummonCursorItem Box For Bones #17941 |
| event\_say · 6>7>16 | e.message:findi("new acolyte of peace") or e.message:findi("retrieve the peacekeeper staffs") or e.message:findi("battle the undead") or e.message:findi("important missions") or e.message:findi("track down the staff") → player:GetFactionValue(NPC) \>= 100 → e.message:findi("important missions") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Lumi_Stergnon.lua#L17) \[track down the staff\] · High, Guard, learned, priests, require, skilled, battle |
| event\_say · 6>7>18 | e.message:findi("new acolyte of peace") or e.message:findi("retrieve the peacekeeper staffs") or e.message:findi("battle the undead") or e.message:findi("important missions") or e.message:findi("track down the staff") → player:GetFactionValue(NPC) \>= 100 → e.message:findi("track down the staff") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Lumi_Stergnon.lua#L19) High, Hold, Guard, Highpass, mercenaries, mountain, attempt, believe, missing · request, directions |
| event\_say · 6>21 | e.message:findi("new acolyte of peace") or e.message:findi("retrieve the peacekeeper staffs") or e.message:findi("battle the undead") or e.message:findi("important missions") or e.message:findi("track down the staff") → player:GetFactionValue(NPC) \>= 0 | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Lumi_Stergnon.lua#L22) Peacekeepers, yourself, discuss, temple, things, prove |
| event\_say · 6>23 | e.message:findi("new acolyte of peace") or e.message:findi("retrieve the peacekeeper staffs") or e.message:findi("battle the undead") or e.message:findi("important missions") or e.message:findi("track down the staff") → otherwise | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Lumi_Stergnon.lua#L24) Leave, Peacekeepers, Temple, Divine, Light, friend, sight · standing |
| event\_say · 26 | e.message:findi("here to pay homage") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Lumi_Stergnon.lua#L27) prayers, respect, silent, temple, keep |
| event\_trade · 35 | player:GetFactionValue(NPC) \>= 100 and A Box of Bones #13882 | [L36 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Lumi_Stergnon.lua#L36) Continue, eradication, skeletons', fabulous, creates, origins · request, directions • Faction Peace Keepers #298 10 • Faction High Council of Erudin #266 2 • Faction Heretics #265 -2 • QuestReward pool Backpack #17005 \| Belt Pouch #17002 \| Hematite #10018 \| Raw-hide Sleeves #2144 \| Raw-hide Wristbands #2145 \| Raw-hide Gloves #2146 \| Rusty Mace #6011 \| Rusty Morning Star #6016 \| Spell: Cure Poison #15203 \| Spell: Divine Aura #15207 \| Spell: Flash of Light #15201 \| Spell: Lull #15208 \| Spell: Spook the Dead #15209 |
| event\_trade · 43 | Peacekeeper Staff #13816 | [L44 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Lumi_Stergnon.lua#L44) \[important missions\] · Soon, important, missions, supplies, harmony, assist • Faction Peace Keepers #298 10 • Faction High Council of Erudin #266 2 • Faction Heretics #265 -2 • QuestReward pool Backpack #17005 \| Belt Pouch #17002 \| Hematite #10018 \| Raw-hide Sleeves #2144 \| Raw-hide Wristbands #2145 \| Raw-hide Gloves #2146 \| Rusty Mace #6011 \| Rusty Morning Star #6016 \| Worn Great Staff #6012 \| Tattered Wristbands #2109 \| Tattered Skullcap #2101 \| Patchwork Cloak #2106 · XP 2500 · coin math.random(20)c m |
| event\_trade · 50 | Battle Staff #13815 | [L51 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Lumi_Stergnon.lua#L51) \[important missions\] · Soon, important, missions, supplies, harmony, assist • Faction Peace Keepers #298 5 • Faction High Council of Erudin #266 1 • Faction Heretics #265 -1 • QuestReward pool Backpack #17005 \| Belt Pouch #17002 \| Hematite #10018 \| Raw-hide Sleeves #2144 \| Raw-hide Wristbands #2145 \| Raw-hide Gloves #2146 \| Rusty Mace #6011 \| Rusty Morning Star #6016 \| Worn Great Staff #6012 \| Tattered Wristbands #2109 \| Tattered Skullcap #2101 \| Patchwork Cloak #2106 · XP 2500 · coin math.random(10)c m |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00803

**Nolusia Finharn** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Nolusia_Finharn.lua)

NPC candidates 24003

**Inputs** · hail / moodoro / flynn / vasty deep / business / doppelganger / help

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= -100 | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Nolusia_Finharn.lua#L4) Somewhere, beautiful, business, another, evening, imagine · question |
| event\_say · 2>5 | e.message:findi("hail") → otherwise | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Nolusia_Finharn.lua#L6) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 8>9 | e.message:findi("moodoro") → player:GetFactionValue(NPC) \>= -100 | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Nolusia_Finharn.lua#L10) \[Flynn\] · Moodoro, Finharn, Flynn, Merrington, accursed, halfling, brother, named |
| event\_say · 8>11 | e.message:findi("moodoro") → otherwise | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Nolusia_Finharn.lua#L12) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 14>15 | e.message:findi("flynn") → player:GetFactionValue(NPC) \>= -100 | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Nolusia_Finharn.lua#L16) \[Vasty Deep / business\] · Flynn, Merrington, Vasty, Deep, business, stealing, brother, selling, started · directions |
| event\_say · 14>17 | e.message:findi("flynn") → otherwise | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Nolusia_Finharn.lua#L18) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 20>21 | e.message:findi("vasty deep") → player:GetFactionValue(NPC) \>= -100 | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Nolusia_Finharn.lua#L22) Vasty, Deep, Norrath, magical, course, obtain, trying, waters |
| event\_say · 20>23 | e.message:findi("vasty deep") → otherwise | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Nolusia_Finharn.lua#L24) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 26>27 | e.message:findi("business") → player:GetFactionValue(NPC) \>= -100 | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Nolusia_Finharn.lua#L28) \[doppelganger\] · Flynn, Moodoro, Qeynos, Eventually, doppelganger, delivering, replacing, sentenced, caught · conflict |
| event\_say · 26>29 | e.message:findi("business") → otherwise | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Nolusia_Finharn.lua#L30) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 32>33 | e.message:findi("doppelganger") → player:GetFactionValue(NPC) \>= -100 | [L34 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Nolusia_Finharn.lua#L34) \[help\] · Moodoro, Qeynos, Unfortunately, Flynn, High, Council, doppelganger's, guildmaster, esophagus, innards, somehow · directions, question |
| event\_say · 32>35 | e.message:findi("doppelganger") → otherwise | [L36 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Nolusia_Finharn.lua#L36) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 38>39 | e.message:findi("help") → player:GetFactionValue(NPC) \>= -100 | [L40 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Nolusia_Finharn.lua#L40) Flynn, carefully, container, brother, poison, carry · directions |
| event\_say · 38>41 | e.message:findi("help") → otherwise | [L42 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Nolusia_Finharn.lua#L42) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_trade · 50 | Erud's Tonic #13118 | [L51 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Nolusia_Finharn.lua#L51) Flynn, bottle, label, proof, slide, deed · request • Faction Craftkeepers #231 20 • Faction High Council of Erudin #266 2 • Faction Heretics #265 -3 • Faction High Guard of Erudin #267 3 • QuestReward Erud's Tonic #13122 · XP 300 · coin 0c 0s 0g 0p |
| event\_trade · 58 | Label of Erud's Tonic #13123 | [L59 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Nolusia_Finharn.lua#L59) Fantastic, Master, Lanken, manipulating, assured, brother, finding, better • Faction Craftkeepers #231 30 • Faction High Council of Erudin #266 3 • Faction Heretics #265 -4 • Faction High Guard of Erudin #267 4 • QuestReward pool Erud's Tonic #13122 \| Rusty Long Sword #5019 \| Splintering Club #6017 \| Rusty Scimitar #5021 \| Rusty Short Sword #5013 · XP 100 · coin math.random(20)c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00804

**Phloatin Highbrow** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Phloatin_Highbrow.lua)

NPC candidates 24039

**Inputs** · hail / not a sailor / sinnkin

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Phloatin_Highbrow.lua#L3) \[sailor\] · Ahoy, sailor |
| event\_say · 4 | e.message:findi("not a sailor") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Phloatin_Highbrow.lua#L5) Erudin, sailing, sailor, spent, mean · question |
| event\_say · 6 | e.message:findi("sinnkin") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Phloatin_Highbrow.lua#L7) yourself, myself, trying, enjoy, mouth |
| event\_signal · 13 | e.signal == 1 | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Phloatin_Highbrow.lua#L14) That's, Bwaha, assuming, bookworm, closest, library, spell · request • signal Helia\_BlueHawk · 24067, 51 |
| event\_signal · 16 | e.signal == 2 | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Phloatin_Highbrow.lua#L17) Don't, Helia, drink, worry, push |

## T00836

**player** · shared · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/player.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_enter\_zone · 2 | NPC.BoatID == 772 or NPC.BoatID == 773 | signal Sabrina · 24056, 3 |
| event\_enter\_zone · 4 | otherwise | signal Sabrina · 24056, 4 |

## T00805

**Raine Beteria** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Raine_Beteria.lua)

NPC candidates 24021

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:GetFaction(NPC) \<= 5 | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Raine_Beteria.lua#L4) Raine, Beteria, welcome · greeting |
| event\_say · 2>5 | e.message:findi("hail") → otherwise | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Raine_Beteria.lua#L6) Leave, Craftkeepers, consequences, immediately, standing, amongst, welcome · greeting, standing |
| event\_trade · 14>15 | player:GetFaction(NPC) \<= 5 → Blessed Silver Wand #6339 + gold 50 | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Raine_Beteria.lua#L16) enchanted, silver, temple, fully, pouch · trade • QuestReward Glowing Silver Wand #6340 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · 14>18 | player:GetFaction(NPC) \<= 5 → Gleaming Coin of Tash #10792 | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Raine_Beteria.lua#L19) Hehehe, Romar, enchantment, enchanted, kidding, always, placed · gratitude, trade, question • QuestReward Radiant Coin of Tash #10793 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00806

**Rarnan Lapice** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Rarnan_Lapice.lua)

NPC candidates 24048

**Inputs** · hail / cleric of Quellious

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Rarnan_Lapice.lua#L3) \[cleric of Quellious\] · Temple, Divine, Light, Quellious, Tranquility, mistaken, cleric, invite, uphold, enter · question · variable |
| event\_say · 4>5 | e.message:findi("cleric of Quellious") → player:GetFactionValue(NPC) \>= 100 | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Rarnan_Lapice.lua#L6) Testament, Vanear, empty-handed, librarian, further, library, require · request, directions |
| event\_say · 4>7 | e.message:findi("cleric of Quellious") → player:GetFactionValue(NPC) \>= 0 | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Rarnan_Lapice.lua#L8) Peacekeepers, yourself, discuss, temple, things, prove |
| event\_say · 4>9 | e.message:findi("cleric of Quellious") → otherwise | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Rarnan_Lapice.lua#L10) Leave, Peacekeepers, Temple, Divine, Light, friend, sight · standing |
| event\_trade · 18 | player:GetFactionValue(NPC) \>= 100 and Testament of Vanear #13991 | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Rarnan_Lapice.lua#L19) Luckily, Maybe, manuscript, completed, original, already, apology · request, hunt, question • Faction Peace Keepers #298 50 • Faction Heretics #265 12 • Faction High Council of Erudin #266 -12 • QuestReward Spell: Languid Pace #15302 · XP 12500 · coin 0c 0s 20g 3p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00807

**Reklon Gnallen** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Reklon_Gnallen.lua)

NPC candidates 24044

**Inputs** · hail / seek knowledge / seek atonement / temple of peace / paladins / remain vigilant / outcast / fallen from grace / stories / peasant woman / sacrifice

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Reklon_Gnallen.lua#L6) Seek, atonement, knowledge, friend, temple, peace · directions, greeting, question |
| event\_say · 7 | e.message:findi("seek knowledge") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Reklon_Gnallen.lua#L8) interest, specific, things, speak · directions, question |
| event\_say · 9 | e.message:findi("seek atonement") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Reklon_Gnallen.lua#L10) forgiveness, redemption, atonement, committed, strength · directions |
| event\_say · 11 | e.message:findi("temple of peace") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Reklon_Gnallen.lua#L12) Dedicated, Quellious, inspiration, paladins, clerics, receive, temple |
| event\_say · 13 | e.message:findi("paladins") | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Reklon_Gnallen.lua#L14) protection, dishonor, paladins, stalwart, vigilant |
| event\_say · 15 | e.message:findi("remain vigilant") | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Reklon_Gnallen.lua#L16) Few, upholding, assigned, disgrace, foremost, paladins |
| event\_say · 17 | e.message:findi("outcast") | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Reklon_Gnallen.lua#L18) Harsh, dedicated, vigilant, paladin, always, fallen · directions |
| event\_say · 19 | e.message:findi("fallen from grace") | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Reklon_Gnallen.lua#L20) reminders, remember, beliefs, stories, useful |
| event\_say · 21 | e.message:findi("stories") | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Reklon_Gnallen.lua#L22) weakness, paladin, peasant, seduced, guard |
| event\_say · 23 | e.message:findi("peasant woman") | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Reklon_Gnallen.lua#L24) important, chambers, creature, examples, greatest |
| event\_say · 26 | e.message:findi("sacrifice") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Reklon_Gnallen.lua#L27) Quellious, symbolizes, cleansing, sacrifice, strength, release |
| event\_trade · 34 | Tainted Darksteel Breastplate #29001 + Pure Crystal #29006 | [L35 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Reklon_Gnallen.lua#L35) Its, Compassion, Few, Continue, Hold, breastplate, completed, performed, sacrifice, against • QuestReward Gleaming Crested Breastplate #29004 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 37 | Tainted Darksteel Sword #29000 + bucket of pure water #29009 | [L38 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Reklon_Gnallen.lua#L38) Its, Truly, Remember, sacrifice, brother, learned, surface, sword's • QuestReward Gleaming Crested Sword #29003 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 40 | Gleaming Crested Sword #29003 + Gleaming Crested Breastplate #29004 + Gleaming Crested Shield #29005 | [L41 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Reklon_Gnallen.lua#L41) artifacts, cleansing, sacrifice, undertake, yourself · request • QuestReward Mark of Atonement #29010 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00808

**Reko Saltamer** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Reko_Saltamer.lua)

NPC candidates 24085, 24118

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · - | — | [L2 Shout](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Reko_Saltamer.lua#L2) Antonica, Erudin, departing, informed, docks, makes, call |

## T00809

**Sabrina** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sabrina.lua)

NPC candidates 24056

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 2 | e.signal == 1 | start 21 |
| event\_spawn · - | — | spawn\_condition "erudnext", 1, 0 |
| event\_spawn · - | — | spawn\_condition "erudnext", 2, 0 |

## T00810

**Sea King** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sea_King.lua)

NPC candidates 772

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_waypoint\_arrive · 13 | e.wp == 7 | signal Sabrina · 24056, 1 |
| event\_waypoint\_arrive · 15 | e.wp == 8 | signal Sabrina · 24056, 2 • signal Reko\_Saltamer · 24085, 1 |
| event\_waypoint\_arrive · 18 | e.wp == 10 | spawn\_condition "erudnext", 1, 0 • spawn\_condition "erudnext", 2, 0 |
| callback 23 · 18 | e.wp == 10 | Signal 1 |
| callback 35 · 18 | e.wp == 10 | MovePC 98, 2337, 418, -22, 513 |

## T00811

**Sentinel Adrial** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Adrial.lua)

NPC candidates 24094

**Inputs** · kerra isle / wizard guild \| enchanter guild \| magician guild / paladin guild / warrior guild / rogue guild / bard guild / monk guild / temple / inn \| rest / tavern / bank / supplies / king \| leader / what.\* sentinel

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("kerra isle") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Adrial.lua#L3) Kerra, Isle, Erudin, Qeynos, Unlike, Ridge, peaceful, between, cousins, halfway, island |
| event\_say · 4 | e.message:findi("wizard guild") or e.message:findi("enchanter guild") or e.message:findi("magician guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Adrial.lua#L5) Palace, Erud, headquartered, circles, within, magic |
| event\_say · 6 | e.message:findi("paladin guild") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Adrial.lua#L7) Erudite, Temple, Divine, Light, Deepwater, High, Guard, awareness, accepted, paladins, achieve, among · directions |
| event\_say · 8 | e.message:findi("warrior guild") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Adrial.lua#L9) Erudin, High, Guard, Deepwater, Divine, Light, paladins, warriors, members, temples |
| event\_say · 10 | e.message:findi("rogue guild") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Adrial.lua#L11) Erudin, behavior, tolerate, thieves, prison, found |
| event\_say · 12 | e.message:findi("bard guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Adrial.lua#L13) Erudin, Erudites, organization, beautiful, lovely, oddity, bard · directions |
| event\_say · 14 | e.message:findi("monk guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Adrial.lua#L15) Erudin, monks |
| event\_say · 16 | e.message:findi("temple") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Adrial.lua#L17) Temple, Divine, Light, Deepwater, either, healer · directions |
| event\_say · 18 | e.message:findi("inn") or e.message:findi("rest") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Adrial.lua#L19) Vasty, Deep, Inn, accommodate, lower, city, tier |
| event\_say · 20 | e.message:findi("tavern") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Adrial.lua#L21) Erudin, Bluehawk's, establishment, primarily, travelers, called, cater |
| event\_say · 22 | e.message:findi("bank") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Adrial.lua#L23) Palace, Erud, found, bank |
| event\_say · 24 | e.message:findi("supplies") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Adrial.lua#L25) provisions, district, port · directions |
| event\_say · 26 | e.message:findi("king") or e.message:findi("leader") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Adrial.lua#L27) Within, High, Council, Erudin, Gatecallers, Markus, Jaevins, guildmaster, governing, overseer, palace, body · directions |
| event\_say · 28 | e.message:findi("what.\* sentinel") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Adrial.lua#L29) Every, Erudin, High, Guard, Temple, Divine, Light, Deepwater, sentinel, paladin, protect, belong, either |

## T00812

**Sentinel Aegeo** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Aegeo.lua)

NPC candidates 24091

**Inputs** · kerra isle / wizard guild \| enchanter guild \| magician guild / paladin guild / warrior guild / rogue guild / bard guild / monk guild / temple / inn \| rest / tavern / bank / supplies / king \| leader / what.\* sentinel

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("kerra isle") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Aegeo.lua#L3) Kerra, Isle, Erudin, Qeynos, Unlike, Ridge, peaceful, between, cousins, halfway, island |
| event\_say · 4 | e.message:findi("wizard guild") or e.message:findi("enchanter guild") or e.message:findi("magician guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Aegeo.lua#L5) Palace, Erud, headquartered, circles, within, magic |
| event\_say · 6 | e.message:findi("paladin guild") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Aegeo.lua#L7) Erudite, Temple, Divine, Light, Deepwater, High, Guard, awareness, accepted, paladins, achieve, among · directions |
| event\_say · 8 | e.message:findi("warrior guild") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Aegeo.lua#L9) Erudin, High, Guard, Deepwater, Divine, Light, paladins, warriors, members, temples |
| event\_say · 10 | e.message:findi("rogue guild") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Aegeo.lua#L11) Erudin, behavior, tolerate, thieves, prison, found |
| event\_say · 12 | e.message:findi("bard guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Aegeo.lua#L13) Erudin, Erudites, organization, beautiful, lovely, oddity, bard · directions |
| event\_say · 14 | e.message:findi("monk guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Aegeo.lua#L15) Erudin, monks |
| event\_say · 16 | e.message:findi("temple") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Aegeo.lua#L17) Temple, Divine, Light, Deepwater, either, healer · directions |
| event\_say · 18 | e.message:findi("inn") or e.message:findi("rest") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Aegeo.lua#L19) Vasty, Deep, Inn, accommodate, lower, city, tier |
| event\_say · 20 | e.message:findi("tavern") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Aegeo.lua#L21) Erudin, Bluehawk's, establishment, primarily, travelers, called, cater |
| event\_say · 22 | e.message:findi("bank") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Aegeo.lua#L23) Palace, Erud, found, bank |
| event\_say · 24 | e.message:findi("supplies") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Aegeo.lua#L25) provisions, district, port · directions |
| event\_say · 26 | e.message:findi("king") or e.message:findi("leader") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Aegeo.lua#L27) Within, High, Council, Erudin, Gatecallers, Markus, Jaevins, guildmaster, governing, overseer, palace, body · directions |
| event\_say · 28 | e.message:findi("what.\* sentinel") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Aegeo.lua#L29) Every, Erudin, High, Guard, Temple, Divine, Light, Deepwater, sentinel, paladin, protect, belong, either |

## T00813

**Sentinel Belario** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Belario.lua)

NPC candidates 24093

**Inputs** · kerra isle / wizard guild \| enchanter guild \| magician guild / paladin guild / warrior guild / rogue guild / bard guild / monk guild / temple / inn \| rest / tavern / bank / supplies / king \| leader / what.\* sentinel

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("kerra isle") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Belario.lua#L3) Kerra, Isle, Erudin, Qeynos, Unlike, Ridge, peaceful, between, cousins, halfway, island |
| event\_say · 4 | e.message:findi("wizard guild") or e.message:findi("enchanter guild") or e.message:findi("magician guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Belario.lua#L5) Palace, Erud, headquartered, circles, within, magic |
| event\_say · 6 | e.message:findi("paladin guild") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Belario.lua#L7) Erudite, Temple, Divine, Light, Deepwater, High, Guard, awareness, accepted, paladins, achieve, among · directions |
| event\_say · 8 | e.message:findi("warrior guild") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Belario.lua#L9) Erudin, High, Guard, Deepwater, Divine, Light, paladins, warriors, members, temples |
| event\_say · 10 | e.message:findi("rogue guild") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Belario.lua#L11) Erudin, behavior, tolerate, thieves, prison, found |
| event\_say · 12 | e.message:findi("bard guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Belario.lua#L13) Erudin, Erudites, organization, beautiful, lovely, oddity, bard · directions |
| event\_say · 14 | e.message:findi("monk guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Belario.lua#L15) Erudin, monks |
| event\_say · 16 | e.message:findi("temple") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Belario.lua#L17) Temple, Divine, Light, Deepwater, either, healer · directions |
| event\_say · 18 | e.message:findi("inn") or e.message:findi("rest") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Belario.lua#L19) Vasty, Deep, Inn, accommodate, lower, city, tier |
| event\_say · 20 | e.message:findi("tavern") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Belario.lua#L21) Erudin, Bluehawk's, establishment, primarily, travelers, called, cater |
| event\_say · 22 | e.message:findi("bank") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Belario.lua#L23) Palace, Erud, found, bank |
| event\_say · 24 | e.message:findi("supplies") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Belario.lua#L25) provisions, district, port · directions |
| event\_say · 26 | e.message:findi("king") or e.message:findi("leader") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Belario.lua#L27) Within, High, Council, Erudin, Gatecallers, Markus, Jaevins, guildmaster, governing, overseer, palace, body · directions |
| event\_say · 28 | e.message:findi("what.\* sentinel") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Belario.lua#L29) Every, Erudin, High, Guard, Temple, Divine, Light, Deepwater, sentinel, paladin, protect, belong, either |

## T00814

**Sentinel Cymbelin** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Cymbelin.lua)

NPC candidates 24089

**Inputs** · kerra isle / wizard guild \| enchanter guild \| magician guild / paladin guild / warrior guild / rogue guild / bard guild / monk guild / temple / inn \| rest / tavern / bank / supplies / king \| leader / what.\* sentinel

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("kerra isle") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Cymbelin.lua#L3) Kerra, Isle, Erudin, Qeynos, Unlike, Ridge, peaceful, between, cousins, halfway, island |
| event\_say · 4 | e.message:findi("wizard guild") or e.message:findi("enchanter guild") or e.message:findi("magician guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Cymbelin.lua#L5) Palace, Erud, headquartered, circles, within, magic |
| event\_say · 6 | e.message:findi("paladin guild") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Cymbelin.lua#L7) Erudite, Temple, Divine, Light, Deepwater, High, Guard, awareness, accepted, paladins, achieve, among · directions |
| event\_say · 8 | e.message:findi("warrior guild") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Cymbelin.lua#L9) Erudin, High, Guard, Deepwater, Divine, Light, paladins, warriors, members, temples |
| event\_say · 10 | e.message:findi("rogue guild") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Cymbelin.lua#L11) Erudin, behavior, tolerate, thieves, prison, found |
| event\_say · 12 | e.message:findi("bard guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Cymbelin.lua#L13) Erudin, Erudites, organization, beautiful, lovely, oddity, bard · directions |
| event\_say · 14 | e.message:findi("monk guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Cymbelin.lua#L15) Erudin, monks |
| event\_say · 16 | e.message:findi("temple") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Cymbelin.lua#L17) Temple, Divine, Light, Deepwater, either, healer · directions |
| event\_say · 18 | e.message:findi("inn") or e.message:findi("rest") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Cymbelin.lua#L19) Vasty, Deep, Inn, accommodate, lower, city, tier |
| event\_say · 20 | e.message:findi("tavern") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Cymbelin.lua#L21) Erudin, Bluehawk's, establishment, primarily, travelers, called, cater |
| event\_say · 22 | e.message:findi("bank") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Cymbelin.lua#L23) Palace, Erud, found, bank |
| event\_say · 24 | e.message:findi("supplies") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Cymbelin.lua#L25) provisions, district, port · directions |
| event\_say · 26 | e.message:findi("king") or e.message:findi("leader") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Cymbelin.lua#L27) Within, High, Council, Erudin, Gatecallers, Markus, Jaevins, guildmaster, governing, overseer, palace, body · directions |
| event\_say · 28 | e.message:findi("what.\* sentinel") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Cymbelin.lua#L29) Every, Erudin, High, Guard, Temple, Divine, Light, Deepwater, sentinel, paladin, protect, belong, either |

## T00815

**Sentinel Demitri** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Demitri.lua)

NPC candidates 24073

**Inputs** · kerra isle / wizard guild \| enchanter guild \| magician guild / paladin guild / warrior guild / rogue guild / bard guild / monk guild / temple / inn \| rest / tavern / bank / supplies / king \| leader / what.\* sentinel

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("kerra isle") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Demitri.lua#L3) Kerra, Isle, Erudin, Qeynos, Unlike, Ridge, peaceful, between, cousins, halfway, island |
| event\_say · 4 | e.message:findi("wizard guild") or e.message:findi("enchanter guild") or e.message:findi("magician guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Demitri.lua#L5) Palace, Erud, headquartered, circles, within, magic |
| event\_say · 6 | e.message:findi("paladin guild") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Demitri.lua#L7) Erudite, Temple, Divine, Light, Deepwater, High, Guard, awareness, accepted, paladins, achieve, among · directions |
| event\_say · 8 | e.message:findi("warrior guild") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Demitri.lua#L9) Erudin, High, Guard, Deepwater, Divine, Light, paladins, warriors, members, temples |
| event\_say · 10 | e.message:findi("rogue guild") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Demitri.lua#L11) Erudin, behavior, tolerate, thieves, prison, found |
| event\_say · 12 | e.message:findi("bard guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Demitri.lua#L13) Erudin, Erudites, organization, beautiful, lovely, oddity, bard · directions |
| event\_say · 14 | e.message:findi("monk guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Demitri.lua#L15) Erudin, monks |
| event\_say · 16 | e.message:findi("temple") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Demitri.lua#L17) Temple, Divine, Light, Deepwater, either, healer · directions |
| event\_say · 18 | e.message:findi("inn") or e.message:findi("rest") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Demitri.lua#L19) Vasty, Deep, Inn, accommodate, lower, city, tier |
| event\_say · 20 | e.message:findi("tavern") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Demitri.lua#L21) Erudin, Bluehawk's, establishment, primarily, travelers, called, cater |
| event\_say · 22 | e.message:findi("bank") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Demitri.lua#L23) Palace, Erud, found, bank |
| event\_say · 24 | e.message:findi("supplies") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Demitri.lua#L25) provisions, district, port · directions |
| event\_say · 26 | e.message:findi("king") or e.message:findi("leader") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Demitri.lua#L27) Within, High, Council, Erudin, Gatecallers, Markus, Jaevins, guildmaster, governing, overseer, palace, body · directions |
| event\_say · 28 | e.message:findi("what.\* sentinel") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Demitri.lua#L29) Every, Erudin, High, Guard, Temple, Divine, Light, Deepwater, sentinel, paladin, protect, belong, either |

## T00816

**Sentinel Gressio** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Gressio.lua)

NPC candidates 24086

**Inputs** · kerra isle / wizard guild \| enchanter guild \| magician guild / paladin guild / warrior guild / rogue guild / bard guild / monk guild / temple / inn \| rest / tavern / bank / supplies / king \| leader / what.\* sentinel

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("kerra isle") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Gressio.lua#L3) Kerra, Isle, Erudin, Qeynos, Unlike, Ridge, peaceful, between, cousins, halfway, island |
| event\_say · 4 | e.message:findi("wizard guild") or e.message:findi("enchanter guild") or e.message:findi("magician guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Gressio.lua#L5) Palace, Erud, headquartered, circles, within, magic |
| event\_say · 6 | e.message:findi("paladin guild") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Gressio.lua#L7) Erudite, Temple, Divine, Light, Deepwater, High, Guard, awareness, accepted, paladins, achieve, among · directions |
| event\_say · 8 | e.message:findi("warrior guild") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Gressio.lua#L9) Erudin, High, Guard, Deepwater, Divine, Light, paladins, warriors, members, temples |
| event\_say · 10 | e.message:findi("rogue guild") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Gressio.lua#L11) Erudin, behavior, tolerate, thieves, prison, found |
| event\_say · 12 | e.message:findi("bard guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Gressio.lua#L13) Erudin, Erudites, organization, beautiful, lovely, oddity, bard · directions |
| event\_say · 14 | e.message:findi("monk guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Gressio.lua#L15) Erudin, monks |
| event\_say · 16 | e.message:findi("temple") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Gressio.lua#L17) Temple, Divine, Light, Deepwater, either, healer · directions |
| event\_say · 18 | e.message:findi("inn") or e.message:findi("rest") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Gressio.lua#L19) Vasty, Deep, Inn, accommodate, lower, city, tier |
| event\_say · 20 | e.message:findi("tavern") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Gressio.lua#L21) Erudin, Bluehawk's, establishment, primarily, travelers, called, cater |
| event\_say · 22 | e.message:findi("bank") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Gressio.lua#L23) Palace, Erud, found, bank |
| event\_say · 24 | e.message:findi("supplies") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Gressio.lua#L25) provisions, district, port · directions |
| event\_say · 26 | e.message:findi("king") or e.message:findi("leader") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Gressio.lua#L27) Within, High, Council, Erudin, Gatecallers, Markus, Jaevins, guildmaster, governing, overseer, palace, body · directions |
| event\_say · 28 | e.message:findi("what.\* sentinel") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Gressio.lua#L29) Every, Erudin, High, Guard, Temple, Divine, Light, Deepwater, sentinel, paladin, protect, belong, either |

## T00817

**Sentinel Malvol** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Malvol.lua)

NPC candidates 24088

**Inputs** · kerra isle / wizard guild \| enchanter guild \| magician guild / paladin guild / warrior guild / rogue guild / bard guild / monk guild / temple / inn \| rest / tavern / bank / supplies / king \| leader / what.\* sentinel

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("kerra isle") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Malvol.lua#L3) Kerra, Isle, Erudin, Qeynos, Unlike, Ridge, peaceful, between, cousins, halfway, island |
| event\_say · 4 | e.message:findi("wizard guild") or e.message:findi("enchanter guild") or e.message:findi("magician guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Malvol.lua#L5) Palace, Erud, headquartered, circles, within, magic |
| event\_say · 6 | e.message:findi("paladin guild") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Malvol.lua#L7) Erudite, Temple, Divine, Light, Deepwater, High, Guard, awareness, accepted, paladins, achieve, among · directions |
| event\_say · 8 | e.message:findi("warrior guild") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Malvol.lua#L9) Erudin, High, Guard, Deepwater, Divine, Light, paladins, warriors, members, temples |
| event\_say · 10 | e.message:findi("rogue guild") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Malvol.lua#L11) Erudin, behavior, tolerate, thieves, prison, found |
| event\_say · 12 | e.message:findi("bard guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Malvol.lua#L13) Erudin, Erudites, organization, beautiful, lovely, oddity, bard · directions |
| event\_say · 14 | e.message:findi("monk guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Malvol.lua#L15) Erudin, monks |
| event\_say · 16 | e.message:findi("temple") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Malvol.lua#L17) Temple, Divine, Light, Deepwater, either, healer · directions |
| event\_say · 18 | e.message:findi("inn") or e.message:findi("rest") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Malvol.lua#L19) Vasty, Deep, Inn, accommodate, lower, city, tier |
| event\_say · 20 | e.message:findi("tavern") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Malvol.lua#L21) Erudin, Bluehawk's, establishment, primarily, travelers, called, cater |
| event\_say · 22 | e.message:findi("bank") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Malvol.lua#L23) Palace, Erud, found, bank |
| event\_say · 24 | e.message:findi("supplies") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Malvol.lua#L25) provisions, district, port · directions |
| event\_say · 26 | e.message:findi("king") or e.message:findi("leader") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Malvol.lua#L27) Within, High, Council, Erudin, Gatecallers, Markus, Jaevins, guildmaster, governing, overseer, palace, body · directions |
| event\_say · 28 | e.message:findi("what.\* sentinel") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Malvol.lua#L29) Every, Erudin, High, Guard, Temple, Divine, Light, Deepwater, sentinel, paladin, protect, belong, either |

## T00818

**Sentinel Mercutil** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Mercutil.lua)

NPC candidates 24092

**Inputs** · kerra isle / wizard guild \| enchanter guild \| magician guild / paladin guild / warrior guild / rogue guild / bard guild / monk guild / temple / inn \| rest / tavern / bank / supplies / king \| leader / what.\* sentinel

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("kerra isle") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Mercutil.lua#L3) Kerra, Isle, Erudin, Qeynos, Unlike, Ridge, peaceful, between, cousins, halfway, island |
| event\_say · 4 | e.message:findi("wizard guild") or e.message:findi("enchanter guild") or e.message:findi("magician guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Mercutil.lua#L5) Palace, Erud, headquartered, circles, within, magic |
| event\_say · 6 | e.message:findi("paladin guild") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Mercutil.lua#L7) Erudite, Temple, Divine, Light, Deepwater, High, Guard, awareness, accepted, paladins, achieve, among · directions |
| event\_say · 8 | e.message:findi("warrior guild") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Mercutil.lua#L9) Erudin, High, Guard, Deepwater, Divine, Light, paladins, warriors, members, temples |
| event\_say · 10 | e.message:findi("rogue guild") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Mercutil.lua#L11) Erudin, behavior, tolerate, thieves, prison, found |
| event\_say · 12 | e.message:findi("bard guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Mercutil.lua#L13) Erudin, Erudites, organization, beautiful, lovely, oddity, bard · directions |
| event\_say · 14 | e.message:findi("monk guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Mercutil.lua#L15) Erudin, monks |
| event\_say · 16 | e.message:findi("temple") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Mercutil.lua#L17) Temple, Divine, Light, Deepwater, either, healer · directions |
| event\_say · 18 | e.message:findi("inn") or e.message:findi("rest") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Mercutil.lua#L19) Vasty, Deep, Inn, accommodate, lower, city, tier |
| event\_say · 20 | e.message:findi("tavern") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Mercutil.lua#L21) Erudin, Bluehawk's, establishment, primarily, travelers, called, cater |
| event\_say · 22 | e.message:findi("bank") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Mercutil.lua#L23) Palace, Erud, found, bank |
| event\_say · 24 | e.message:findi("supplies") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Mercutil.lua#L25) provisions, district, port · directions |
| event\_say · 26 | e.message:findi("king") or e.message:findi("leader") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Mercutil.lua#L27) Within, High, Council, Erudin, Gatecallers, Markus, Jaevins, guildmaster, governing, overseer, palace, body · directions |
| event\_say · 28 | e.message:findi("what.\* sentinel") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Mercutil.lua#L29) Every, Erudin, High, Guard, Temple, Divine, Light, Deepwater, sentinel, paladin, protect, belong, either |

## T00819

**Sentinel Phylos** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Phylos.lua)

NPC candidates 24077

**Inputs** · kerra isle / wizard guild \| enchanter guild \| magician guild / paladin guild / warrior guild / rogue guild / bard guild / monk guild / temple / inn \| rest / tavern / bank / supplies / king \| leader / what.\* sentinel

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("kerra isle") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Phylos.lua#L3) Kerra, Isle, Erudin, Qeynos, Unlike, Ridge, peaceful, between, cousins, halfway, island |
| event\_say · 4 | e.message:findi("wizard guild") or e.message:findi("enchanter guild") or e.message:findi("magician guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Phylos.lua#L5) Palace, Erud, headquartered, circles, within, magic |
| event\_say · 6 | e.message:findi("paladin guild") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Phylos.lua#L7) Erudite, Temple, Divine, Light, Deepwater, High, Guard, awareness, accepted, paladins, achieve, among · directions |
| event\_say · 8 | e.message:findi("warrior guild") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Phylos.lua#L9) Erudin, High, Guard, Deepwater, Divine, Light, paladins, warriors, members, temples |
| event\_say · 10 | e.message:findi("rogue guild") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Phylos.lua#L11) Erudin, behavior, tolerate, thieves, prison, found |
| event\_say · 12 | e.message:findi("bard guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Phylos.lua#L13) Erudin, Erudites, organization, beautiful, lovely, oddity, bard · directions |
| event\_say · 14 | e.message:findi("monk guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Phylos.lua#L15) Erudin, monks |
| event\_say · 16 | e.message:findi("temple") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Phylos.lua#L17) Temple, Divine, Light, Deepwater, either, healer · directions |
| event\_say · 18 | e.message:findi("inn") or e.message:findi("rest") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Phylos.lua#L19) Vasty, Deep, Inn, accommodate, lower, city, tier |
| event\_say · 20 | e.message:findi("tavern") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Phylos.lua#L21) Erudin, Bluehawk's, establishment, primarily, travelers, called, cater |
| event\_say · 22 | e.message:findi("bank") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Phylos.lua#L23) Palace, Erud, found, bank |
| event\_say · 24 | e.message:findi("supplies") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Phylos.lua#L25) provisions, district, port · directions |
| event\_say · 26 | e.message:findi("king") or e.message:findi("leader") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Phylos.lua#L27) Within, High, Council, Erudin, Gatecallers, Markus, Jaevins, guildmaster, governing, overseer, palace, body · directions |
| event\_say · 28 | e.message:findi("what.\* sentinel") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Phylos.lua#L29) Every, Erudin, High, Guard, Temple, Divine, Light, Deepwater, sentinel, paladin, protect, belong, either |

## T00820

**Sentinel Polix** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Polix.lua)

NPC candidates 24082

**Inputs** · kerra isle / wizard guild \| enchanter guild \| magician guild / paladin guild / warrior guild / rogue guild / bard guild / monk guild / temple / inn \| rest / tavern / bank / supplies / king \| leader / what.\* sentinel

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("kerra isle") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Polix.lua#L3) Kerra, Isle, Erudin, Qeynos, Unlike, Ridge, peaceful, between, cousins, halfway, island |
| event\_say · 4 | e.message:findi("wizard guild") or e.message:findi("enchanter guild") or e.message:findi("magician guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Polix.lua#L5) Palace, Erud, headquartered, circles, within, magic |
| event\_say · 6 | e.message:findi("paladin guild") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Polix.lua#L7) Erudite, Temple, Divine, Light, Deepwater, High, Guard, awareness, accepted, paladins, achieve, among · directions |
| event\_say · 8 | e.message:findi("warrior guild") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Polix.lua#L9) Erudin, High, Guard, Deepwater, Divine, Light, paladins, warriors, members, temples |
| event\_say · 10 | e.message:findi("rogue guild") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Polix.lua#L11) Erudin, behavior, tolerate, thieves, prison, found |
| event\_say · 12 | e.message:findi("bard guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Polix.lua#L13) Erudin, Erudites, organization, beautiful, lovely, oddity, bard · directions |
| event\_say · 14 | e.message:findi("monk guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Polix.lua#L15) Erudin, monks |
| event\_say · 16 | e.message:findi("temple") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Polix.lua#L17) Temple, Divine, Light, Deepwater, either, healer · directions |
| event\_say · 18 | e.message:findi("inn") or e.message:findi("rest") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Polix.lua#L19) Vasty, Deep, Inn, accommodate, lower, city, tier |
| event\_say · 20 | e.message:findi("tavern") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Polix.lua#L21) Erudin, Bluehawk's, establishment, primarily, travelers, called, cater |
| event\_say · 22 | e.message:findi("bank") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Polix.lua#L23) Palace, Erud, found, bank |
| event\_say · 24 | e.message:findi("supplies") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Polix.lua#L25) provisions, district, port · directions |
| event\_say · 26 | e.message:findi("king") or e.message:findi("leader") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Polix.lua#L27) Within, High, Council, Erudin, Gatecallers, Markus, Jaevins, guildmaster, governing, overseer, palace, body · directions |
| event\_say · 28 | e.message:findi("what.\* sentinel") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Polix.lua#L29) Every, Erudin, High, Guard, Temple, Divine, Light, Deepwater, sentinel, paladin, protect, belong, either |

## T00821

**Sentinel Silvis** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Silvis.lua)

NPC candidates 24083

**Inputs** · kerra isle / wizard guild \| enchanter guild \| magician guild / paladin guild / warrior guild / rogue guild / bard guild / monk guild / temple / inn \| rest / tavern / bank / supplies / king \| leader / what.\* sentinel

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("kerra isle") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Silvis.lua#L3) Kerra, Isle, Erudin, Qeynos, Unlike, Ridge, peaceful, between, cousins, halfway, island |
| event\_say · 4 | e.message:findi("wizard guild") or e.message:findi("enchanter guild") or e.message:findi("magician guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Silvis.lua#L5) Palace, Erud, headquartered, circles, within, magic |
| event\_say · 6 | e.message:findi("paladin guild") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Silvis.lua#L7) Erudite, Temple, Divine, Light, Deepwater, High, Guard, awareness, accepted, paladins, achieve, among · directions |
| event\_say · 8 | e.message:findi("warrior guild") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Silvis.lua#L9) Erudin, High, Guard, Deepwater, Divine, Light, paladins, warriors, members, temples |
| event\_say · 10 | e.message:findi("rogue guild") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Silvis.lua#L11) Erudin, behavior, tolerate, thieves, prison, found |
| event\_say · 12 | e.message:findi("bard guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Silvis.lua#L13) Erudin, Erudites, organization, beautiful, lovely, oddity, bard · directions |
| event\_say · 14 | e.message:findi("monk guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Silvis.lua#L15) Erudin, monks |
| event\_say · 16 | e.message:findi("temple") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Silvis.lua#L17) Temple, Divine, Light, Deepwater, either, healer · directions |
| event\_say · 18 | e.message:findi("inn") or e.message:findi("rest") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Silvis.lua#L19) Vasty, Deep, Inn, accommodate, lower, city, tier |
| event\_say · 20 | e.message:findi("tavern") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Silvis.lua#L21) Erudin, Bluehawk's, establishment, primarily, travelers, called, cater |
| event\_say · 22 | e.message:findi("bank") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Silvis.lua#L23) Palace, Erud, found, bank |
| event\_say · 24 | e.message:findi("supplies") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Silvis.lua#L25) provisions, district, port · directions |
| event\_say · 26 | e.message:findi("king") or e.message:findi("leader") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Silvis.lua#L27) Within, High, Council, Erudin, Gatecallers, Markus, Jaevins, guildmaster, governing, overseer, palace, body · directions |
| event\_say · 28 | e.message:findi("what.\* sentinel") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Silvis.lua#L29) Every, Erudin, High, Guard, Temple, Divine, Light, Deepwater, sentinel, paladin, protect, belong, either |

## T00822

**Sentinel Tybal** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Tybal.lua)

NPC candidates 24087

**Inputs** · kerra isle / wizard guild \| enchanter guild \| magician guild / paladin guild / warrior guild / rogue guild / bard guild / monk guild / temple / inn \| rest / tavern / bank / supplies / king \| leader / what.\* sentinel

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("kerra isle") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Tybal.lua#L3) Kerra, Isle, Erudin, Qeynos, Unlike, Ridge, peaceful, between, cousins, halfway, island |
| event\_say · 4 | e.message:findi("wizard guild") or e.message:findi("enchanter guild") or e.message:findi("magician guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Tybal.lua#L5) Palace, Erud, headquartered, circles, within, magic |
| event\_say · 6 | e.message:findi("paladin guild") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Tybal.lua#L7) Erudite, Temple, Divine, Light, Deepwater, High, Guard, awareness, accepted, paladins, achieve, among · directions |
| event\_say · 8 | e.message:findi("warrior guild") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Tybal.lua#L9) Erudin, High, Guard, Deepwater, Divine, Light, paladins, warriors, members, temples |
| event\_say · 10 | e.message:findi("rogue guild") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Tybal.lua#L11) Erudin, behavior, tolerate, thieves, prison, found |
| event\_say · 12 | e.message:findi("bard guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Tybal.lua#L13) Erudin, Erudites, organization, beautiful, lovely, oddity, bard · directions |
| event\_say · 14 | e.message:findi("monk guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Tybal.lua#L15) Erudin, monks |
| event\_say · 16 | e.message:findi("temple") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Tybal.lua#L17) Temple, Divine, Light, Deepwater, either, healer · directions |
| event\_say · 18 | e.message:findi("inn") or e.message:findi("rest") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Tybal.lua#L19) Vasty, Deep, Inn, accommodate, lower, city, tier |
| event\_say · 20 | e.message:findi("tavern") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Tybal.lua#L21) Erudin, Bluehawk's, establishment, primarily, travelers, called, cater |
| event\_say · 22 | e.message:findi("bank") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Tybal.lua#L23) Palace, Erud, found, bank |
| event\_say · 24 | e.message:findi("supplies") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Tybal.lua#L25) provisions, district, port · directions |
| event\_say · 26 | e.message:findi("king") or e.message:findi("leader") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Tybal.lua#L27) Within, High, Council, Erudin, Gatecallers, Markus, Jaevins, guildmaster, governing, overseer, palace, body · directions |
| event\_say · 28 | e.message:findi("what.\* sentinel") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Tybal.lua#L29) Every, Erudin, High, Guard, Temple, Divine, Light, Deepwater, sentinel, paladin, protect, belong, either |

## T00823

**Sentinel Ursulo** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Ursulo.lua)

NPC candidates 24090

**Inputs** · kerra isle / wizard guild \| enchanter guild \| magician guild / paladin guild / warrior guild / rogue guild / bard guild / monk guild / temple / inn \| rest / tavern / bank / supplies / king \| leader / what.\* sentinel

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("kerra isle") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Ursulo.lua#L3) Kerra, Isle, Erudin, Qeynos, Unlike, Ridge, peaceful, between, cousins, halfway, island |
| event\_say · 4 | e.message:findi("wizard guild") or e.message:findi("enchanter guild") or e.message:findi("magician guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Ursulo.lua#L5) Palace, Erud, headquartered, circles, within, magic |
| event\_say · 6 | e.message:findi("paladin guild") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Ursulo.lua#L7) Erudite, Temple, Divine, Light, Deepwater, High, Guard, awareness, accepted, paladins, achieve, among · directions |
| event\_say · 8 | e.message:findi("warrior guild") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Ursulo.lua#L9) Erudin, High, Guard, Deepwater, Divine, Light, paladins, warriors, members, temples |
| event\_say · 10 | e.message:findi("rogue guild") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Ursulo.lua#L11) Erudin, behavior, tolerate, thieves, prison, found |
| event\_say · 12 | e.message:findi("bard guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Ursulo.lua#L13) Erudin, Erudites, organization, beautiful, lovely, oddity, bard · directions |
| event\_say · 14 | e.message:findi("monk guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Ursulo.lua#L15) Erudin, monks |
| event\_say · 16 | e.message:findi("temple") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Ursulo.lua#L17) Temple, Divine, Light, Deepwater, either, healer · directions |
| event\_say · 18 | e.message:findi("inn") or e.message:findi("rest") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Ursulo.lua#L19) Vasty, Deep, Inn, accommodate, lower, city, tier |
| event\_say · 20 | e.message:findi("tavern") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Ursulo.lua#L21) Erudin, Bluehawk's, establishment, primarily, travelers, called, cater |
| event\_say · 22 | e.message:findi("bank") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Ursulo.lua#L23) Palace, Erud, found, bank |
| event\_say · 24 | e.message:findi("supplies") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Ursulo.lua#L25) provisions, district, port · directions |
| event\_say · 26 | e.message:findi("king") or e.message:findi("leader") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Ursulo.lua#L27) Within, High, Council, Erudin, Gatecallers, Markus, Jaevins, guildmaster, governing, overseer, palace, body · directions |
| event\_say · 28 | e.message:findi("what.\* sentinel") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Ursulo.lua#L29) Every, Erudin, High, Guard, Temple, Divine, Light, Deepwater, sentinel, paladin, protect, belong, either |

## T00824

**Sentinel Venci** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Venci.lua)

NPC candidates 24069

**Inputs** · kerra isle / wizard guild \| enchanter guild \| magician guild / paladin guild / warrior guild / rogue guild / bard guild / monk guild / temple / inn \| rest / tavern / bank / supplies / king \| leader / what.\* sentinel

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("kerra isle") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Venci.lua#L3) Kerra, Isle, Erudin, Qeynos, Unlike, Ridge, peaceful, between, cousins, halfway, island |
| event\_say · 4 | e.message:findi("wizard guild") or e.message:findi("enchanter guild") or e.message:findi("magician guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Venci.lua#L5) Palace, Erud, headquartered, circles, within, magic |
| event\_say · 6 | e.message:findi("paladin guild") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Venci.lua#L7) Erudite, Temple, Divine, Light, Deepwater, High, Guard, awareness, accepted, paladins, achieve, among · directions |
| event\_say · 8 | e.message:findi("warrior guild") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Venci.lua#L9) Erudin, High, Guard, Deepwater, Divine, Light, paladins, warriors, members, temples |
| event\_say · 10 | e.message:findi("rogue guild") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Venci.lua#L11) Erudin, behavior, tolerate, thieves, prison, found |
| event\_say · 12 | e.message:findi("bard guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Venci.lua#L13) Erudin, Erudites, organization, beautiful, lovely, oddity, bard · directions |
| event\_say · 14 | e.message:findi("monk guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Venci.lua#L15) Erudin, monks |
| event\_say · 16 | e.message:findi("temple") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Venci.lua#L17) Temple, Divine, Light, Deepwater, either, healer · directions |
| event\_say · 18 | e.message:findi("inn") or e.message:findi("rest") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Venci.lua#L19) Vasty, Deep, Inn, accommodate, lower, city, tier |
| event\_say · 20 | e.message:findi("tavern") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Venci.lua#L21) Erudin, Bluehawk's, establishment, primarily, travelers, called, cater |
| event\_say · 22 | e.message:findi("bank") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Venci.lua#L23) Palace, Erud, found, bank |
| event\_say · 24 | e.message:findi("supplies") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Venci.lua#L25) provisions, district, port · directions |
| event\_say · 26 | e.message:findi("king") or e.message:findi("leader") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Venci.lua#L27) Within, High, Council, Erudin, Gatecallers, Markus, Jaevins, guildmaster, governing, overseer, palace, body · directions |
| event\_say · 28 | e.message:findi("what.\* sentinel") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sentinel_Venci.lua#L29) Every, Erudin, High, Guard, Temple, Divine, Light, Deepwater, sentinel, paladin, protect, belong, either |

## T00825

**Sinnkin Highbrow** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sinnkin_Highbrow.lua)

NPC candidates 24038

**Inputs** · hail / erud's tonic / phloatin / kiss

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sinnkin_Highbrow.lua#L3) Don't, currently, bookworm, forever, scholar, working · greeting, question |
| event\_say · 4 | e.message:findi("erud's tonic") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sinnkin_Highbrow.lua#L5) Erud's, Tonic, concern, none |
| event\_say · 6 | e.message:findi("phloatin") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sinnkin_Highbrow.lua#L7) Phloatin, Highbrow, grogging, brother, spends |
| event\_say · 8 | e.message:findi("kiss") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sinnkin_Highbrow.lua#L9) question • attack player.Name |
| event\_trade · 17 | Innoruuk's Kiss of Death #13121 | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Sinnkin_Highbrow.lua#L18) Maybe, figured, library, genius, giving, inside · request • Faction Erudite Citizen (Race) #694 5 • QuestReward Erud's Tonic #13118 · XP 50 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00826

**Soulbinder Altira Mamar** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Soulbinder_Altira_Mamar.lua)

NPC candidates 24035

**Inputs** · Hail / bind my soul

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("Hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Soulbinder_Altira_Mamar.lua#L5) \[bind your soul\] · Order, Eternity, reincarnated, location, returns, member, bound · greeting · variable |
| event\_say · 6 | e.message:findi("bind my soul") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Soulbinder_Altira_Mamar.lua#L7) Binding, return, soul · request, conflict • CastSpell 2049, player.ID, 0, 1 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00827

**Stofo Olan** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Stofo_Olan.lua)

NPC candidates 24013

**Inputs** · hail / discover / material / teacher / ink of the dark / mechanical pen / white paper

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Stofo_Olan.lua#L5) discovered, materials, wonderful, required, teacher |
| event\_say · 6 | e.message:findi("discover") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Stofo_Olan.lua#L7) Serpent, information, researching, concerning, discovered, history |
| event\_say · 8 | e.message:findi("material") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Stofo_Olan.lua#L9) information, mechanical, materials, paper, white · request |
| event\_say · 10 | e.message:findi("teacher") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Stofo_Olan.lua#L11) Jeb, Lumsed, Kunark, discovered, regions, teacher, lands, newly · directions |
| event\_say · 12 | e.message:findi("ink of the dark") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Stofo_Olan.lua#L13) Dark, Safe, illusions, protected, maladies, thievery, provide |
| event\_say · 14 | e.message:findi("mechanical pen") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Stofo_Olan.lua#L15) question, answer, figure, travel, unable · directions |
| event\_say · 16 | e.message:findi("white paper") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Stofo_Olan.lua#L17) However, Karanas, Search, enchanted, ordinary, thoughts, writings, contact |
| event\_trade · 25 | Mechanical Pen #10600 + Ink of the Dark #10601 + White Paper #10602 | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Stofo_Olan.lua#L26) interested, teacher, wanted, found, notes • Faction Truespirit #404 100 • QuestReward Copy of Notes #10603 · XP 5000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00828

**Tiam Khonsir** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Tiam_Khonsir.lua)

NPC candidates 24053

**Inputs** · hail / yes / come.\* serve our lord / quest of greater importance / harpoon no more

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Tiam_Khonsir.lua#L3) Deepwater, Knights, Ocean, Lord, Prexus, follower, servants, order · greeting, question · variable |
| event\_say · 4 | e.message:findi("yes") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Tiam_Khonsir.lua#L5) \[come to serve our Lord\] · Lord, perseverence, followers, devotion, destiny, destroy · hunt, question · variable |
| event\_say · 6>7 | e.message:findi("come.\* serve our lord") → player:GetFactionValue(NPC) \>= -200 | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Tiam_Khonsir.lua#L8) destructive, admiration, continent, scuttling, devotion · request, hunt, trade |
| event\_say · 6>9 | e.message:findi("come.\* serve our lord") → otherwise | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Tiam_Khonsir.lua#L10) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 12>13 | e.message:findi("quest of greater importance") → player:GetFactionValue(NPC) \>= 100 | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Tiam_Khonsir.lua#L14) Breya, brief, sent · directions · variable |
| event\_say · 12>15 | e.message:findi("quest of greater importance") → player:GetFactionValue(NPC) \>= 0 | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Tiam_Khonsir.lua#L16) dedication, discuss, matters, cause, prove |
| event\_say · 12>17 | e.message:findi("quest of greater importance") → otherwise | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Tiam_Khonsir.lua#L18) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 20 | e.message:findi("harpoon no more") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Tiam_Khonsir.lua#L21) Quite, unfortunate, indeed, pity · variable |
| event\_trade · 29 | player:GetFactionValue(NPC) \>= -200 and (mlr \> 0) | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Tiam_Khonsir.lua#L31) \[quest of greater importance\] · Wonderful, apocalypse, importance, primitive, dwelling, wondrous · request, gratitude · variable • Faction Deepwater Knights #242 7 • Faction High Council of Erudin #266 1 • Faction Heretics #265 -1 • QuestReward none · exp 3800 · gold math.random(6) · silver math.random(0,9) · copper math.random(0,9) |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00829

**Ticar Lorestring** · say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Ticar_Lorestring.lua)

NPC candidates 24097

**Inputs** · hail / mail \| deliver \| Qeynos / interested / deliver \| Qeynos

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Ticar_Lorestring.lua#L5) \[interested / mail\] · League, Antonican, Bards, delivering, interested, helping, mail · greeting, question · variable |
| event\_say · 6 | e.message:findi("mail") and not e.message:findi("deliver") and not e.message:findi("Qeynos") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Ticar_Lorestring.lua#L7) \[interested\] · League, Antonican, Bards, adventurers, interested, travelers, messages, central · trade, question |
| event\_say · 8 | e.message:findi("interested") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Ticar_Lorestring.lua#L9) \[deliver / Qeynos\] · Qeynos, messages, deliver, needs, mail · request, directions, question |
| event\_say · 10 | e.message:findi("deliver") and e.message:findi("Qeynos") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Ticar_Lorestring.lua#L11) Tralyn, Marsinger, Qeynos, compensate, troubles, letter, guild, bard · request, directions • SummonCursorItem A Bardic Letter (Qeynos) #18151 |

## T00830

**Tol Nicelot** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Tol_Nicelot.lua)

NPC candidates 24037

**Inputs** · hail / moodoro / nolusia

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Tol_Nicelot.lua#L3) strangers, waste |
| event\_say · 4 | e.message:findi("moodoro") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Tol_Nicelot.lua#L5) Moodoro, Finharn, Qeynos, Nolusia, execution, indulging, babbling, executed, visiting |
| event\_say · 6 | e.message:findi("nolusia") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Tol_Nicelot.lua#L7) Nolusia, Craftkeepers, Erudin, Palace, guildmaster, member, lives |

## T00831

**Tomekeeper Danl** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Tomekeeper_Danl.lua)

NPC candidates 24034

**Inputs** · hail / rare find / lheao

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Tomekeeper_Danl.lua#L3) \[rare finds\] · Feel, Learning, educational, collection, interested, literature, purchasing |
| event\_say · 4 | e.message:findi("rare find") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Tomekeeper_Danl.lua#L5) Although, influential, interested, literature, possession, interest · request, directions, trade |
| event\_say · 6 | e.message:findi("lheao") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Tomekeeper_Danl.lua#L7) Lheao, Erudin, Although, Immortals, conversation, predecessor, insightful, interested, profession · directions |
| event\_trade · 14 | Immortals #18195 | [L15 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Tomekeeper_Danl.lua#L15) \[Lheao\] · Lheao, interested, acquiring, persuade, prepared, referral · request, directions • QuestReward Danl's Reference #1682 · XP 0 · coin 3c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00832

**Vynon Estaliun** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Vynon_Estaliun.lua)

NPC candidates 24045

**Inputs** · hail / desire to face fear

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Vynon_Estaliun.lua#L3) \[desire to face fear\] · Peacekeepers, tranquility, paladin, welcome, desire, temple · directions, greeting |
| event\_say · 4>5 | e.message:findi("desire to face fear") → player:GetFactionValue(NPC) \>= 100 | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Vynon_Estaliun.lua#L6) Toxxulia, Forest, Kerra, Ridge, Somehow, catfisher, opposite, water's, bridge, along · request, directions |
| event\_say · 4>7 | e.message:findi("desire to face fear") → player:GetFactionValue(NPC) \>= 0 | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Vynon_Estaliun.lua#L8) Peacekeepers, yourself, discuss, temple, things, prove |
| event\_say · 4>9 | e.message:findi("desire to face fear") → otherwise | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Vynon_Estaliun.lua#L10) Leave, Peacekeepers, Temple, Divine, Light, friend, sight · standing |
| event\_trade · 18 | player:GetFactionValue(NPC) \>= 100 and Fishy Cat Tail #13884 | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Vynon_Estaliun.lua#L19) reward, knew, work · request, gratitude • Faction Peace Keepers #298 5 • Faction High Council of Erudin #266 1 • Faction Heretics #265 -1 • QuestReward pool Torch #13002 \| Brass Ring #13053 · XP 2000 · coin math.random(10)c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00833

**Weligon Steelherder** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Weligon_Steelherder.lua)

NPC candidates 24065

**Inputs** · hail / deepwater task / peacekeeper.\* staff / prove allegiance.\* erudin / ocean protection / hunt.\* diseased shark / collect.\* pearls.\* odus / honored member / harpoon no more / deepwater harpoon

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Weligon_Steelherder.lua#L3) \[Deepwater tasks\] · Deepwater, Temple, Prexus, Ocean, Lord, Forgive, conversation, complete, interest, courage, wisdom · directions, greeting · variable |
| event\_say · 4>5 | e.message:findi("deepwater task") → player:GetFactionValue(NPC) \>= 200 | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Weligon_Steelherder.lua#L6) \[Peacekeeper battlestaff / Deepwater harpoon / ocean protection\] · Deepwater, Temple, Peacekeeper, battlestaff, protection, harpoon, always, duties |
| event\_say · 4>7 | e.message:findi("deepwater task") → player:GetFactionValue(NPC) \>= 0 | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Weligon_Steelherder.lua#L8) Deepwater, Knights, dislike, accept, reason, cause, truly |
| event\_say · 4>9 | e.message:findi("deepwater task") → otherwise | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Weligon_Steelherder.lua#L10) Deepwater, Knights, leave, best, vile, ways · standing |
| event\_say · 12>13 | e.message:findi("peacekeeper.\* staff") → player:GetFactionValue(NPC) \>= 100 | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Weligon_Steelherder.lua#L14) \[collect the Pearls of Odus\] · Every, Erudin, High, Guard, Deepwater, Temple, Divine, Light, Pearls, Odus, battlestaff, creation, imbedded, mystical · request |
| event\_say · 12>15 | e.message:findi("peacekeeper.\* staff") → player:GetFactionValue(NPC) \>= 0 | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Weligon_Steelherder.lua#L16) Deepwater, Knights, dislike, accept, reason, cause, truly |
| event\_say · 12>17 | e.message:findi("peacekeeper.\* staff") → otherwise | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Weligon_Steelherder.lua#L18) Deepwater, Knights, leave, best, vile, ways · standing |
| event\_say · 20>21 | e.message:findi("prove allegiance.\* erudin") → player:GetFactionValue(NPC) \>= 350 | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Weligon_Steelherder.lua#L22) Antonica, Odus, Qeynos, Deepwater, Harpoon, exterminate, architects, ourselves, connect, erected · request, directions |
| event\_say · 20>23 | e.message:findi("prove allegiance.\* erudin") → player:GetFactionValue(NPC) \>= 0 | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Weligon_Steelherder.lua#L24) Deepwater, Knights, dislike, accept, reason, cause, truly |
| event\_say · 20>25 | e.message:findi("prove allegiance.\* erudin") → otherwise | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Weligon_Steelherder.lua#L26) Deepwater, Knights, leave, best, vile, ways · standing |
| event\_say · 28>29 | e.message:findi("ocean protection") → player:GetFactionValue(NPC) \>= 150 | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Weligon_Steelherder.lua#L30) \[hunt the diseased shark\] · Prexus, creatures, carrying, delivers, diseased, endanger · hunt, directions |
| event\_say · 28>31 | e.message:findi("ocean protection") → player:GetFactionValue(NPC) \>= 0 | [L32 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Weligon_Steelherder.lua#L32) Deepwater, Knights, dislike, accept, reason, cause, truly |
| event\_say · 28>33 | e.message:findi("ocean protection") → otherwise | [L34 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Weligon_Steelherder.lua#L34) Deepwater, Knights, leave, best, vile, ways · standing |
| event\_say · 36>37 | e.message:findi("hunt.\* diseased shark") → player:GetFactionValue(NPC) \>= 150 | [L38 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Weligon_Steelherder.lua#L38) collected, diseased, combine, remains, return · request, gratitude • SummonCursorItem Empty Shark Bag #17938 |
| event\_say · 36>40 | e.message:findi("hunt.\* diseased shark") → player:GetFactionValue(NPC) \>= 0 | [L41 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Weligon_Steelherder.lua#L41) Deepwater, Knights, dislike, accept, reason, cause, truly |
| event\_say · 36>42 | e.message:findi("hunt.\* diseased shark") → otherwise | [L43 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Weligon_Steelherder.lua#L43) Deepwater, Knights, leave, best, vile, ways · standing |
| event\_say · 45>46 | e.message:findi("collect.\* pearls.\* odus") → player:GetFactionValue(NPC) \>= 100 | [L47 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Weligon_Steelherder.lua#L47) Erudin, Pearls, Odus, Fill, shark-infested, combine, grounds, venture, harbor · request • SummonCursorItem Empty Bag #17939 |
| event\_say · 45>49 | e.message:findi("collect.\* pearls.\* odus") → player:GetFactionValue(NPC) \>= 0 | [L50 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Weligon_Steelherder.lua#L50) Deepwater, Knights, dislike, accept, reason, cause, truly |
| event\_say · 45>51 | e.message:findi("collect.\* pearls.\* odus") → otherwise | [L52 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Weligon_Steelherder.lua#L52) Deepwater, Knights, leave, best, vile, ways · standing |
| event\_say · 54>55 | e.message:findi("honored member") → player:GetFactionValue(NPC) \>= 50 | [L56 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Weligon_Steelherder.lua#L56) righteousness, shines, within, light |
| event\_say · 54>57 | e.message:findi("honored member") → player:GetFactionValue(NPC) \>= 0 | [L58 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Weligon_Steelherder.lua#L58) Deepwater, Knights, dislike, accept, reason, cause, truly |
| event\_say · 54>59 | e.message:findi("honored member") → otherwise | [L60 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Weligon_Steelherder.lua#L60) Deepwater, Knights, leave, best, vile, ways · standing |
| event\_say · 62 | e.message:findi("harpoon no more") | [L63 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Weligon_Steelherder.lua#L63) Deepwater, High, Council, Sentry, Xyrin, Temple, Marr, distribution, restricted, harpoon's, outsider, awarded |
| event\_say · 64 | e.message:findi("deepwater harpoon") | [L65 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Weligon_Steelherder.lua#L65) \[prove allegiance to Erudin\] · Deepwater, Nobility, Erudin, distressing, allegiance, yourself, calling, harpoon · question |
| event\_trade · - | — | [L71 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Weligon_Steelherder.lua#L71) engineers, called, heads, three, list |
| event\_trade · 73 | player:GetFactionValue(NPC) \>= 150 and Bag of Shark Remains #13876 | [L74 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Weligon_Steelherder.lua#L74) Prexus, Deepwater, Knights, breastplate, perfection, barnacle, follower, swimming • Faction Deepwater Knights #242 20 • Faction High Council of Erudin #266 3 • Faction Heretics #265 -3 • QuestReward Barnacle Breastplate #12194 · XP 2500 · coin 0c 0s 0g 0p |
| event\_trade · 80 | player:GetFactionValue(NPC) \>= 100 and Full Bag of Pearls #13879 | [L81 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Weligon_Steelherder.lua#L81) Fine, Deepwater, Knight, Peacekeeper, Prexus, excellent, addition, yourself, almost, create · gratitude • Faction Deepwater Knights #242 5 • Faction High Council of Erudin #266 1 • Faction Heretics #265 -1 • QuestReward pool Patchwork Tunic #2104 \| Patchwork Cloak #2106 \| Patchwork Sleeves #2108 \| Patchwork Pants #2111 \| Patchwork Boots #2112 · XP 1000 · coin 9c 3s 1g 0p |
| event\_trade · 87 | player:GetFactionValue(NPC) \>= 350 and A Sealed List #18835 + Human Decapitated Head #13838 + Dwarf Decapitated Head #13839 + Gnome Decapitated Head #13840 | [L88 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Weligon_Steelherder.lua#L88) \[harpoon is no more\] · Prexus, Erudin, Erudites, Deep, Six, intelligent, allegiance, knowledge, paramount, bridge's · conflict • Faction Deepwater Knights #242 25 • Faction High Council of Erudin #266 3 • Faction Heretics #265 -3 • QuestReward Deep Six Cutlass #5377 · XP 100 · coin 0c 0s 0g 0p |
| event\_trade · 94 | A tattered note #18725 | [L95 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Weligon_Steelherder.lua#L95) Deepwater, Knights, Wear, Prexus, Laoni, watchful, started, studies, welcome, sister · directions, greeting • Faction Deepwater Knights #242 100 • Faction High Council of Erudin #266 15 • Faction Heretics #265 -15 • QuestReward Old Blue Tunic\* #13544 · XP 20 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00834

**Weltria Ostriss** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Weltria_Ostriss.lua)

NPC candidates 24017

**Inputs** · hail / am capable

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Weltria_Ostriss.lua#L3) Erudin, Kobold, maintaining, collection, historical, detailing, obtaining · question · variable |
| event\_say · 4 | e.message:findi("am capable") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Weltria_Ostriss.lua#L5) collected, scrolls, return, case · request • SummonCursorItem Large Scroll Case #17058 |
| event\_trade · 13 | Kobold History Collection #31825 | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudnext/Weltria_Ostriss.lua#L14) Kobold, historical, gratitude, addition, valuable, workings · variable • Faction Merchants of Erudin #289 5 • Faction High Council of Erudin #266 3 • Faction High Guard of Erudin #267 3 • QuestReward none · XP 1500 · coin 0c 0s 0g 50p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

