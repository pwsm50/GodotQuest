# Velketor's Labyrinth · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a blizzard spider](#t05453) · [A chill](#t05434) · [a crystalline devourer](#t05454) · [a crystalline hunter](#t05455) · [a crystalline watcher](#t05456) · [a shimmering orb](#t05457) · [A stalagtite](#t05435) · [A tentacle](#t05436) · [a velium broodling](#t05458) · [a velium hunter](#t05459) · [a velium stalker](#t05460) · [Bjoron Axefall](#t05437) · [Bledrek](#t05432) · [Brumen Firehammer](#t05438) · [Bryma Loftaxe](#t05439) · [Dlemin Whiteforge](#t05440) · [Drella Stonegrinder](#t05441) · [Frekka Alebringer](#t05442) · [From no where](#t05443) · [Ice](#t05444) · [Icy Guardian](#t05445) · [Kerdelb](#t05433) · [Khlem Alestone](#t05446) · [Something seems](#t05447) · [TerrorSpawner](#t05448) · [The Brood Master](#t05449) · [The hair](#t05450) · [The walls](#t05451) · [You are](#t05452)

## T05453

**a blizzard spider** · quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/velketor/a_blizzard_spider.lua)

NPC candidates 112000

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "loot", 1000 |
| event\_timer · - | — | stop\_timer "loot" |
| event\_timer · 7>9 | math.random(100) \< 6 → setdrop \< 15 | AddItem Crystalline Silk Thread #1829 · 1 • AddItem Crystalline Silk Thread #1829 · 1 |
| event\_timer · 7>12 | math.random(100) \< 6 → setdrop \< 60 | AddItem Crystalline Silk Thread #1829 · 1 • AddItem Crystalline Silk Thread #1829 · 1 • AddItem Crystalline Silk Thread #1829 · 1 |
| event\_timer · 7>16 | math.random(100) \< 6 → otherwise | AddItem Crystalline Silk Thread #1829 · 1 • AddItem Crystalline Silk Thread #1829 · 1 • AddItem Crystalline Silk Thread #1829 · 1 • AddItem Crystalline Silk Thread #1829 · 1 |

## T05434

**A chill** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/velketor/A_chill.lua)

NPC candidates 112071

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined == true | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/velketor/A_chill.lua#L3) existence, beast, fades, spine, down • spawn2 eq.ChooseRandom(112098,112076,112098,112077), 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |

## T05454

**a crystalline devourer** · quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/velketor/a_crystalline_devourer.lua)

NPC candidates 112004

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "loot", 1000 |
| event\_timer · - | — | stop\_timer "loot" |
| event\_timer · 7>9 | math.random(100) \< 31 → setdrop \< 15 | AddItem Crystalline Silk Thread #1829 · 1 • AddItem Crystalline Silk Thread #1829 · 1 |
| event\_timer · 7>12 | math.random(100) \< 31 → setdrop \< 60 | AddItem Crystalline Silk Thread #1829 · 1 • AddItem Crystalline Silk Thread #1829 · 1 • AddItem Crystalline Silk Thread #1829 · 1 |
| event\_timer · 7>16 | math.random(100) \< 31 → otherwise | AddItem Crystalline Silk Thread #1829 · 1 • AddItem Crystalline Silk Thread #1829 · 1 • AddItem Crystalline Silk Thread #1829 · 1 • AddItem Crystalline Silk Thread #1829 · 1 |

## T05455

**a crystalline hunter** · quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/velketor/a_crystalline_hunter.lua)

NPC candidates 112044

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "loot", 1000 |
| event\_timer · - | — | stop\_timer "loot" |
| event\_timer · 7>9 | math.random(100) \< 31 → setdrop \< 15 | AddItem Crystalline Silk Thread #1829 · 1 • AddItem Crystalline Silk Thread #1829 · 1 |
| event\_timer · 7>12 | math.random(100) \< 31 → setdrop \< 60 | AddItem Crystalline Silk Thread #1829 · 1 • AddItem Crystalline Silk Thread #1829 · 1 • AddItem Crystalline Silk Thread #1829 · 1 |
| event\_timer · 7>16 | math.random(100) \< 31 → otherwise | AddItem Crystalline Silk Thread #1829 · 1 • AddItem Crystalline Silk Thread #1829 · 1 • AddItem Crystalline Silk Thread #1829 · 1 • AddItem Crystalline Silk Thread #1829 · 1 |

## T05456

**a crystalline watcher** · quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/velketor/a_crystalline_watcher.lua)

NPC candidates 112001

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "loot", 1000 |
| event\_timer · - | — | stop\_timer "loot" |
| event\_timer · 7>9 | math.random(100) \< 31 → setdrop \< 15 | AddItem Crystalline Silk Thread #1829 · 1 • AddItem Crystalline Silk Thread #1829 · 1 |
| event\_timer · 7>12 | math.random(100) \< 31 → setdrop \< 60 | AddItem Crystalline Silk Thread #1829 · 1 • AddItem Crystalline Silk Thread #1829 · 1 • AddItem Crystalline Silk Thread #1829 · 1 |
| event\_timer · 7>16 | math.random(100) \< 31 → otherwise | AddItem Crystalline Silk Thread #1829 · 1 • AddItem Crystalline Silk Thread #1829 · 1 • AddItem Crystalline Silk Thread #1829 · 1 • AddItem Crystalline Silk Thread #1829 · 1 |

## T05457

**a shimmering orb** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/velketor/a_shimmering_orb.lua)

NPC candidates 112092

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity ex - 65, ex + 65, ey - 65, ey + 65, ez - 10, ez + 20 |
| event\_enter · - | — | CastSpell 2098, player.ID, 0, 1 |
| event\_enter · - | — | depop\_with\_timer |

## T05435

**A stalagtite** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/velketor/A_stalagtite.lua)

NPC candidates 112075

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined == true | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/velketor/A_stalagtite.lua#L3) suddenly, comes, life • spawn2 eq.ChooseRandom(112098,112076,112098,112077), 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |

## T05436

**A tentacle** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/velketor/A_tentacle.lua)

NPC candidates 112079

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined == true | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/velketor/A_tentacle.lua#L3) strikes • spawn2 eq.ChooseRandom(112098,112076,112098,112077), 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |

## T05458

**a velium broodling** · quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/velketor/a_velium_broodling.lua)

NPC candidates 112027

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "loot", 1000 |
| event\_timer · - | — | stop\_timer "loot" |
| event\_timer · 7>9 | math.random(100) \< 36 → setdrop \< 15 | AddItem Crystalline Silk Thread #1829 · 1 • AddItem Crystalline Silk Thread #1829 · 1 |
| event\_timer · 7>12 | math.random(100) \< 36 → setdrop \< 60 | AddItem Crystalline Silk Thread #1829 · 1 • AddItem Crystalline Silk Thread #1829 · 1 • AddItem Crystalline Silk Thread #1829 · 1 |
| event\_timer · 7>16 | math.random(100) \< 36 → otherwise | AddItem Crystalline Silk Thread #1829 · 1 • AddItem Crystalline Silk Thread #1829 · 1 • AddItem Crystalline Silk Thread #1829 · 1 • AddItem Crystalline Silk Thread #1829 · 1 |

## T05459

**a velium hunter** · quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/velketor/a_velium_hunter.lua)

NPC candidates 112028

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "loot", 1000 |
| event\_timer · - | — | stop\_timer "loot" |
| event\_timer · 7>9 | math.random(100) \< 36 → setdrop \< 15 | AddItem Crystalline Silk Thread #1829 · 1 • AddItem Crystalline Silk Thread #1829 · 1 |
| event\_timer · 7>12 | math.random(100) \< 36 → setdrop \< 60 | AddItem Crystalline Silk Thread #1829 · 1 • AddItem Crystalline Silk Thread #1829 · 1 • AddItem Crystalline Silk Thread #1829 · 1 |
| event\_timer · 7>16 | math.random(100) \< 36 → otherwise | AddItem Crystalline Silk Thread #1829 · 1 • AddItem Crystalline Silk Thread #1829 · 1 • AddItem Crystalline Silk Thread #1829 · 1 • AddItem Crystalline Silk Thread #1829 · 1 |

## T05460

**a velium stalker** · quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/velketor/a_velium_stalker.lua)

NPC candidates 112019

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "loot", 1000 |
| event\_timer · - | — | stop\_timer "loot" |
| event\_timer · 7>9 | math.random(100) \< 36 → setdrop \< 15 | AddItem Crystalline Silk Thread #1829 · 1 • AddItem Crystalline Silk Thread #1829 · 1 |
| event\_timer · 7>12 | math.random(100) \< 36 → setdrop \< 60 | AddItem Crystalline Silk Thread #1829 · 1 • AddItem Crystalline Silk Thread #1829 · 1 • AddItem Crystalline Silk Thread #1829 · 1 |
| event\_timer · 7>16 | math.random(100) \< 36 → otherwise | AddItem Crystalline Silk Thread #1829 · 1 • AddItem Crystalline Silk Thread #1829 · 1 • AddItem Crystalline Silk Thread #1829 · 1 • AddItem Crystalline Silk Thread #1829 · 1 |

## T05437

**Bjoron Axefall** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/velketor/Bjoron_Axefall.lua)

NPC candidates 112031

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/velketor/Bjoron_Axefall.lua#L3) beginning |
| event\_signal · 8 | e.signal == 1 | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/velketor/Bjoron_Axefall.lua#L9) beginning • signal Khlem\_Alestone · 112032, 1 |

## T05432

**Bledrek** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/velketor/%23Bledrek.lua)

NPC candidates 112010

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 Bled · 112013, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## T05438

**Brumen Firehammer** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/velketor/Brumen_Firehammer.lua)

NPC candidates 112034

**Inputs** · hail / staring / bear / sleep / dlemin / velketor

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/velketor/Brumen_Firehammer.lua#L3) eyeballs, staring, pluck |
| event\_say · 4 | e.message:findi("staring") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/velketor/Brumen_Firehammer.lua#L5) corner, course, bear, cave |
| event\_say · 6 | e.message:findi("bear") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/velketor/Brumen_Firehammer.lua#L7) Huge, Dlemin, waiting, hungry, blind, claws, sleep · question · variable |
| event\_say · 8 | e.message:findi("sleep") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/velketor/Brumen_Firehammer.lua#L9) Forever, awake, sleep, stay |
| event\_say · 10 | e.message:findi("dlemin") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/velketor/Brumen_Firehammer.lua#L11) Dlemin, staring, avenge, friend, stops, bear · hunt |
| event\_say · 12 | e.message:findi("velketor") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/velketor/Brumen_Firehammer.lua#L13) Velketor, sleep, bear |
| event\_signal · 18 | e.signal == 1 | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/velketor/Brumen_Firehammer.lua#L19) corner, course, bear, cave |

## T05439

**Bryma Loftaxe** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/velketor/Bryma_Loftaxe.lua)

NPC candidates 112036

**Inputs** · hail / frekka / experimented / leave / glrarm / velketor

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/velketor/Bryma_Loftaxe.lua#L3) Speak, Frekka, outlander, whispers, others, softly |
| event\_say · 4 | e.message:findi("frekka") | [L5 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/velketor/Bryma_Loftaxe.lua#L5) experimented, whispers, loudly, return, leave · request, standing |
| event\_say · 6 | e.message:findi("experimented") | [L7 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/velketor/Bryma_Loftaxe.lua#L7) Frekka's, whispers, placed, beast, bear, head • signal Frekka\_Alebringer · 112037, 1 |
| event\_say · 9 | e.message:findi("leave") | [L10 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/velketor/Bryma_Loftaxe.lua#L10) Velketor, Glrarm, Bryma, enchantment, impossible, whispers, herself, husband · standing • signal Brumen\_Firehammer · 112034, 1 |
| event\_say · 12 | e.message:findi("glrarm") | [L13 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/velketor/Bryma_Loftaxe.lua#L13) Velketor, Glrarm, Velketors, Bryma, horrible, laughter, citadel, outside, quietly · standing |
| event\_say · 14 | e.message:findi("velketor") | [L15 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/velketor/Bryma_Loftaxe.lua#L15) Rallos, Zek, Kael, Drakkel, sorcerer, whispers, against, twisted, giant |

## T05440

**Dlemin Whiteforge** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/velketor/Dlemin_Whiteforge.lua)

NPC candidates 112035

**Inputs** · hail / velketor

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/velketor/Dlemin_Whiteforge.lua#L3) fierce, growls, bear, cave |
| event\_say · 4 | e.message:findi("velketor") | [L5 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/velketor/Dlemin_Whiteforge.lua#L5) hungrily, licks, lips |

## T05441

**Drella Stonegrinder** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/velketor/Drella_Stonegrinder.lua)

NPC candidates 112033

**Inputs** · hail / beginning / velketor

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/velketor/Drella_Stonegrinder.lua#L3) beginning |
| event\_say · 4 | e.message:findi("beginning") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/velketor/Drella_Stonegrinder.lua#L5) things • signal Bjoron\_Axefall · 112031, 1 |
| event\_say · 7 | e.message:findi("velketor") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/velketor/Drella_Stonegrinder.lua#L8) citadel, master |

## T05442

**Frekka Alebringer** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/velketor/Frekka_Alebringer.lua)

NPC candidates 112037

**Inputs** · hail / experiment / beast / eating your mind / velketor / help

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/velketor/Frekka_Alebringer.lua#L3) experiments, noise, reach, words, ears |
| event\_say · 4 | e.message:findi("experiment") | [L5 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/velketor/Frekka_Alebringer.lua#L5) Frekka, screams, beasts, clasps, shakes, alone · standing • signal Brumen\_Firehammer · 112034, 1 |
| event\_say · 7 | e.message:findi("beast") | [L8 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/velketor/Frekka_Alebringer.lua#L8) eating, howls, head, mind, pain |
| event\_say · 9 | e.message:findi("eating your mind") | [L10 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/velketor/Frekka_Alebringer.lua#L10) ignore, tenses, trys |
| event\_say · 11 | e.message:findi("velketor") | [L12 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/velketor/Frekka_Alebringer.lua#L12) Sorcerer, Frekka, screams, agony, wails, mind |
| event\_say · 13 | e.message:findi("help") | [L14 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/velketor/Frekka_Alebringer.lua#L14) Leave, Frekka, screams, winces, fool, head, pain · standing, conflict |
| event\_signal · 19 | e.signal == 1 | [L20 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/velketor/Frekka_Alebringer.lua#L20) ignore, tenses, trys |

## T05443

**From no where** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/velketor/From_no_where.lua)

NPC candidates 112070

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined == true | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/velketor/From_no_where.lua#L3) springs, attack, terror · conflict • spawn2 eq.ChooseRandom(112098,112076,112098,112076), 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |

## T05444

**Ice** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/velketor/Ice.lua)

NPC candidates 112078

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined == true | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/velketor/Ice.lua#L3) crystalline, shimmers, emerges, beast, floor • spawn2 eq.ChooseRandom(112098,112076,112098,112077), 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |

## T05445

**Icy Guardian** · quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/velketor/Icy_Guardian.lua)

NPC candidates 112029

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "loot", 1000 |
| event\_timer · - | — | stop\_timer "loot" |
| event\_timer · 7>9 | math.random(100) \< 36 → setdrop \< 15 | AddItem Crystalline Silk Thread #1829 · 1 • AddItem Crystalline Silk Thread #1829 · 1 |
| event\_timer · 7>12 | math.random(100) \< 36 → setdrop \< 60 | AddItem Crystalline Silk Thread #1829 · 1 • AddItem Crystalline Silk Thread #1829 · 1 • AddItem Crystalline Silk Thread #1829 · 1 |
| event\_timer · 7>16 | math.random(100) \< 36 → otherwise | AddItem Crystalline Silk Thread #1829 · 1 • AddItem Crystalline Silk Thread #1829 · 1 • AddItem Crystalline Silk Thread #1829 · 1 • AddItem Crystalline Silk Thread #1829 · 1 |

## T05433

**Kerdelb** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/velketor/%23Kerdelb.lua)

NPC candidates 112009

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 Kerd · 112016, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## T05446

**Khlem Alestone** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/velketor/Khlem_Alestone.lua)

NPC candidates 112032

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/velketor/Khlem_Alestone.lua#L3) begining |
| event\_signal · 8 | e.signal == 1 | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/velketor/Khlem_Alestone.lua#L9) Middle |

## T05447

**Something seems** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/velketor/Something_seems.lua)

NPC candidates 112100

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined == true | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/velketor/Something_seems.lua#L3) shadows, lunges • spawn2 eq.ChooseRandom(112098,112076,112098,112077), 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |

## T05448

**TerrorSpawner** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/velketor/TerrorSpawner.lua)

NPC candidates 112097

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 45, xloc + 45, yloc - 45, yloc + 45, zloc - 3, zloc + 6 |
| event\_enter · - | — | spawn2 eq.ChooseRandom(112076,112076,112076,112077), 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_enter · - | — | depop\_with\_timer |

## T05449

**The Brood Master** · quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/velketor/The_Brood_Master.lua)

NPC candidates 112058

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "loot", 1000 |
| event\_timer · - | — | stop\_timer "loot" |
| event\_timer · 7>9 | math.random(100) \< 36 → setdrop \< 15 | AddItem Crystalline Silk Thread #1829 · 1 • AddItem Crystalline Silk Thread #1829 · 1 |
| event\_timer · 7>12 | math.random(100) \< 36 → setdrop \< 60 | AddItem Crystalline Silk Thread #1829 · 1 • AddItem Crystalline Silk Thread #1829 · 1 • AddItem Crystalline Silk Thread #1829 · 1 |
| event\_timer · 7>16 | math.random(100) \< 36 → otherwise | AddItem Crystalline Silk Thread #1829 · 1 • AddItem Crystalline Silk Thread #1829 · 1 • AddItem Crystalline Silk Thread #1829 · 1 • AddItem Crystalline Silk Thread #1829 · 1 |

## T05450

**The hair** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/velketor/The_hair.lua)

NPC candidates 112089

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined == true | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/velketor/The_hair.lua#L3) straight, stands, neck • spawn2 eq.ChooseRandom(112098,112076,112098,112077), 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |

## T05451

**The walls** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/velketor/The_walls.lua)

NPC candidates 112099

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined == true | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/velketor/The_walls.lua#L3) shimmer, lunges, within, beast, seem • spawn2 eq.ChooseRandom(112098,112076,112098,112077), 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |

## T05452

**You are** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/velketor/You_are.lua)

NPC candidates 112069

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined == true | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/velketor/You_are.lua#L3) assaulted, freezing, hissing, blast, sound • spawn2 eq.ChooseRandom(112098,112076,112098,112077), 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |

