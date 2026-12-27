# Plane of Earth · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[218068](#i04558) · [A Deadly Earth Armadillo](#i04559) · [A Decaying Spelunker](#i04560) · [A Fearsome Earthcrafter](#i04561) · [A Gemmed Guardian](#i04562) · [A Gemmed Rock Man](#i04563) · [A Glass Formation](#i04564) · [A Korascian Hunter](#i04565) · [A Korascian Warlord](#i04566) · [A Majestic Gemwalker](#i04567) · [A Miniature Dustrunner](#i04568) · [A Monsterous Earthwalker](#i04569) · [A Mudfilled Earth Golem](#i04570) · [A Needlescale Hatchling](#i04571) · [A Perfect Rock Formation](#i04572) · [A Prismatic Basilisk](#i04573) · [A Pristine Gem Golem](#i04574) · [A Shimmering Gem Sentry](#i04575) · [A Small Rockmonster](#i04576) · [A Stone Abomination](#i04556) · [A Tenacious Arborean](#i04577) · [A Vekerchiki Drone](#i04578) · [A Vekerchiki Warrior](#i04579) · [A Young Cave Geonid](#i04580) · [A Young Frog](#i04581) · [An Ancient Vekerchiki Champion](#i04582) · [An Earthen Crusader](#i04557) · [An Unfinished Stonewalker](#i04583) · [croc trap](#i04544) · [earth trap](#i04545) · [ent trap](#i04546) · [Galsinak Earthrumble](#i04584) · [gem trap](#i04547) · [geonid trap](#i04548) · [Glimmerstone](#i04585) · [jewel trap](#i04549) · [korascian trap](#i04550) · [mud trap](#i04551) · [rock trap](#i04552) · [script init](#i04589) · [stone trap](#i04553) · [Tantisala Jaggedtooth](#i04586) · [The Living Earth](#i04587) · [tree trap](#i04554) · [Tribal Leader Diseranon](#i04588) · [undead trap](#i04555) · [Vekerchiki trap](#i04543)

## I04558

**218068** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/poeartha/218068.lua)

Empty file. No dialogue inferred.

## I04559

**A Deadly Earth Armadillo** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/poeartha/A_Deadly_Earth_Armadillo.lua)

NPC candidates 218007

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 3 | which == 1 | spawn2 A\_Miniature\_Dustrunner · 218054, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_death\_complete · 5 | which == 2 | spawn2 A\_Miniature\_Dustrunner · 218054, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • spawn2 A\_Miniature\_Dustrunner · 218054, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_death\_complete · 8 | which == 3 | spawn2 A\_Miniature\_Dustrunner · 218054, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • spawn2 A\_Miniature\_Dustrunner · 218054, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • spawn2 A\_Miniature\_Dustrunner · 218054, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## I04560

**A Decaying Spelunker** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/poeartha/A_Decaying_Spelunker.lua)

NPC candidates 218133

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'depop', 900 \* 1000 |
| event\_timer · 17 | e.timer == 'depop' | depop |

## I04561

**A Fearsome Earthcrafter** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/poeartha/A_Fearsome_Earthcrafter.lua)

NPC candidates 218008

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'depop', 900 \* 1000 |
| event\_timer · 17 | e.timer == 'depop' | depop |

## I04562

**A Gemmed Guardian** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/poeartha/A_Gemmed_Guardian.lua)

NPC candidates 218134

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'depop', 900 \* 1000 |
| event\_timer · 17 | e.timer == 'depop' | depop |

## I04563

**A Gemmed Rock Man** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/poeartha/A_Gemmed_Rock_Man.lua)

NPC candidates 218066

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'depop', 900 \* 1000 |
| event\_timer · 17 | e.timer == 'depop' | depop |

## I04564

**A Glass Formation** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/poeartha/A_Glass_Formation.lua)

NPC candidates 218088

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'depop', 900 \* 1000 |
| event\_timer · 17 | e.timer == 'depop' | depop |

## I04565

**A Korascian Hunter** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/poeartha/A_Korascian_Hunter.lua)

NPC candidates 218004

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'depop', 900 \* 1000 |
| event\_timer · 16 | e.timer == 'depop' | depop |

## I04566

**A Korascian Warlord** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/poeartha/A_Korascian_Warlord.lua)

NPC candidates 218065

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'depop', 900 \* 1000 |
| event\_timer · 16 | e.timer == 'depop' | depop |

## I04567

**A Majestic Gemwalker** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/poeartha/A_Majestic_Gemwalker.lua)

NPC candidates 218001

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'depop', 900 \* 1000 |
| event\_timer · 17 | e.timer == 'depop' | depop |

## I04568

**A Miniature Dustrunner** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/poeartha/A_Miniature_Dustrunner.lua)

NPC candidates 218054

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'depop', 900 \* 1000 |
| event\_timer · 17 | e.timer == 'depop' | depop |

## I04569

**A Monsterous Earthwalker** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/poeartha/A_Monsterous_Earthwalker.lua)

NPC candidates 218098

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'depop', 900 \* 1000 |
| event\_timer · 17 | e.timer == 'depop' | depop |

## I04570

**A Mudfilled Earth Golem** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/poeartha/A_Mudfilled_Earth_Golem.lua)

NPC candidates 218099

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'depop', 900 \* 1000 |
| event\_timer · 17 | e.timer == 'depop' | depop |

## I04571

**A Needlescale Hatchling** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/poeartha/A_Needlescale_Hatchling.lua)

NPC candidates 218080

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'depop', 900 \* 1000 |
| event\_timer · 17 | e.timer == 'depop' | depop |

## I04572

**A Perfect Rock Formation** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/poeartha/A_Perfect_Rock_Formation.lua)

NPC candidates 218083

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'depop', 900 \* 1000 |
| event\_timer · 17 | e.timer == 'depop' | depop |

## I04573

**A Prismatic Basilisk** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/poeartha/A_Prismatic_Basilisk.lua)

NPC candidates 218100

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'depop', 900 \* 1000 |
| event\_timer · 17 | e.timer == 'depop' | depop |

## I04574

**A Pristine Gem Golem** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/poeartha/A_Pristine_Gem_Golem.lua)

NPC candidates 218101

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'depop', 900 \* 1000 |
| event\_timer · 17 | e.timer == 'depop' | depop |

## I04575

**A Shimmering Gem Sentry** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/poeartha/A_Shimmering_Gem_Sentry.lua)

NPC candidates 218087

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'depop', 900 \* 1000 |
| event\_timer · 17 | e.timer == 'depop' | depop |

## I04576

**A Small Rockmonster** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/poeartha/A_Small_Rockmonster.lua)

NPC candidates 218075

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'depop', 900 \* 1000 |
| event\_timer · 17 | e.timer == 'depop' | depop |

## I04556

**A Stone Abomination** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/poeartha/218016.lua)

NPC candidates 218016

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'depop', 900 \* 1000 |
| event\_timer · 17 | e.timer == 'depop' | depop |

## I04577

**A Tenacious Arborean** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/poeartha/A_Tenacious_Arborean.lua)

NPC candidates 218086

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'depop', 900 \* 1000 |
| event\_timer · 17 | e.timer == 'depop' | depop |

## I04578

**A Vekerchiki Drone** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/poeartha/A_Vekerchiki_Drone.lua)

NPC candidates 218047

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'depop', 900 \* 1000 |
| event\_timer · 17 | e.timer == 'depop' | depop |

## I04579

**A Vekerchiki Warrior** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/poeartha/A_Vekerchiki_Warrior.lua)

NPC candidates 218025

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'depop', 900 \* 1000 |
| event\_timer · 17 | e.timer == 'depop' | depop |

## I04580

**A Young Cave Geonid** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/poeartha/A_Young_Cave_Geonid.lua)

NPC candidates 218046

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'depop', 900 \* 1000 |
| event\_timer · 17 | e.timer == 'depop' | depop |

## I04581

**A Young Frog** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/poeartha/A_Young_Frog.lua)

NPC candidates 218048

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'depop', 900 \* 1000 |
| event\_timer · 16 | e.timer == 'depop' | depop |

## I04582

**An Ancient Vekerchiki Champion** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/poeartha/An_Ancient_Vekerchiki_Champion.lua)

NPC candidates 218052

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'depop', 900 \* 1000 |
| event\_timer · 17 | e.timer == 'depop' | depop |

## I04557

**An Earthen Crusader** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/poeartha/218027.lua)

NPC candidates 218027

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'depop', 900 \* 1000 |
| event\_timer · 16 | e.timer == 'depop' | depop |

## I04583

**An Unfinished Stonewalker** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/poeartha/An_Unfinished_Stonewalker.lua)

NPC candidates 218036

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'depop', 900 \* 1000 |
| event\_timer · 16 | e.timer == 'depop' | depop |

## I04544

**croc trap** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/poeartha/%2523croc_trap.lua)

NPC candidates 218104

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2>4 | e.joined → roll \>= 85 | [L5 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/poeartha/%2523croc_trap.lua#L5) beneath, monster, begins, rubble, rumble • spawn2 A\_Prismatic\_Basilisk · 218100, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |
| event\_combat · 2>8 | e.joined → otherwise | [L9 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/poeartha/%2523croc_trap.lua#L9) beneath, monster, begins, rubble, rumble • spawn2 A\_Needlescale\_Basilisk · 218006, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |

## I04545

**earth trap** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/poeartha/%2523earth_trap.lua)

NPC candidates 218108

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2>4 | e.joined → roll \>= 85 | spawn2 The\_Living\_Earth · 218115, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |
| event\_combat · 2>7 | e.joined → otherwise | spawn2 An\_Earthen\_Crusader · 218027, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |

## I04546

**ent trap** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/poeartha/%2523ent_trap.lua)

NPC candidates 218105

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2>4 | e.joined → roll \>= 85 | spawn2 Tribal\_Leader\_Diseranon · 218081, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |
| event\_combat · 2>7 | e.joined → otherwise | spawn2 A\_Fearsome\_Earthcrafter · 218008, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |

## I04584

**Galsinak Earthrumble** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/poeartha/Galsinak_Earthrumble.lua)

NPC candidates 218116

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'depop', 900 \* 1000 |
| event\_timer · 16 | e.timer == 'depop' | depop |

## I04547

**gem trap** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/poeartha/%2523gem_trap.lua)

NPC candidates 218111

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2>4 | e.joined → roll \>= 85 | spawn2 A\_Shimmering\_Gem\_Sentry · 218087, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |
| event\_combat · 2>7 | e.joined → otherwise | spawn2 eq.ChooseRandom(218088,218005), 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |

## I04548

**geonid trap** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/poeartha/%2523geonid_trap.lua)

NPC candidates 218112

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2>4 | e.joined → roll \>= 85 | spawn2 Glimmerstone · 218074, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |
| event\_combat · 2>7 | e.joined → otherwise | spawn2 A\_Young\_Cave\_Geonid · 218046, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |

## I04585

**Glimmerstone** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/poeartha/Glimmerstone.lua)

NPC candidates 218074

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'depop', 900 \* 1000 |
| event\_timer · 17 | e.timer == 'depop' | depop |

## I04549

**jewel trap** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/poeartha/%2523jewel_trap.lua)

NPC candidates 218113

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2>4 | e.joined → roll \>= 85 | spawn2 A\_Perfect\_Rock\_Formation · 218083, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |
| event\_combat · 2>7 | e.joined → otherwise | spawn2 eq.ChooseRandom(218066,218001), 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |

## I04550

**korascian trap** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/poeartha/%2523korascian_trap.lua)

NPC candidates 218110

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2>4 | e.joined → roll \>= 85 | spawn2 A\_Korascian\_Warlord · 218065, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |
| event\_combat · 2>7 | e.joined → otherwise | spawn2 eq.ChooseRandom(218048,218004), 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |

## I04551

**mud trap** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/poeartha/%2523mud_trap.lua)

NPC candidates 218109

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2>4 | e.joined → roll \>= 85 | spawn2 A\_Monsterous\_Earthwalker · 218098, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |
| event\_combat · 2>7 | e.joined → otherwise | spawn2 A\_Mudfilled\_Earth\_Golem · 218099, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |

## I04552

**rock trap** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/poeartha/%2523rock_trap.lua)

NPC candidates 218103

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2>4 | e.joined → roll \>= 85 | spawn2 A\_Pristine\_Gem\_Golem · 218101, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |
| event\_combat · 2>7 | e.joined → otherwise | spawn2 A\_Small\_Rockmonster · 218075, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |

## I04589

**script init** · shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/poeartha/script_init.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | load\_encounter 'Rings' |

## I04553

**stone trap** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/poeartha/%2523stone_trap.lua)

NPC candidates 218107

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2>4 | e.joined → roll \>= 85 | spawn2 Galsinak\_Earthrumble · 218116, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |
| event\_combat · 2>7 | e.joined → otherwise | spawn2 eq.ChooseRandom(218036,218016), 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |

## I04586

**Tantisala Jaggedtooth** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/poeartha/Tantisala_Jaggedtooth.lua)

NPC candidates 218038

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | set\_timer 'Hardblur', 180 \* 1000 • set\_timer 'Softblur', 6 \* 1000 |
| event\_combat · 5 | otherwise | stop\_timer 'Hardblur' • stop\_timer 'Softblur' |

## I04587

**The Living Earth** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/poeartha/The_Living_Earth.lua)

NPC candidates 218115

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'depop', 900 \* 1000 |
| event\_timer · 17 | e.timer == 'depop' | depop |

## I04554

**tree trap** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/poeartha/%2523tree_trap.lua)

NPC candidates 218114

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2>4 | e.joined → roll \>= 85 | spawn2 Calris\_Bristlebranch · 218117, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |
| event\_combat · 2>7 | e.joined → otherwise | spawn2 A\_Tenacious\_Arborean · 218086, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |

## I04588

**Tribal Leader Diseranon** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/poeartha/Tribal_Leader_Diseranon.lua)

NPC candidates 218081

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'depop', 900 \* 1000 |
| event\_timer · 17 | e.timer == 'depop' | depop |

## I04555

**undead trap** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/poeartha/%2523undead_trap.lua)

NPC candidates 218132

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | spawn2 A\_Decaying\_Spelunker · 218133, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |

## I04543

**Vekerchiki trap** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/poeartha/%2523Vekerchiki_trap.lua)

NPC candidates 218106

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2>4 | e.joined → roll \>= 85 | spawn2 An\_Ancient\_Vekerchiki\_Champion · 218052, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |
| event\_combat · 2>7 | e.joined → otherwise | spawn2 eq.ChooseRandom(218047,218025), 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |

