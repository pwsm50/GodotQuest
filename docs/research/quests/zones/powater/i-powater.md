# Plane of Water · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a hraquis icefiend](#i05363) · [a little frog](#i05364) · [a regrua waterfiend](#i05365) · [a swarm](#i05355) · [a swarm](#i05356) · [a triloun vaporfiend](#i05366) · [a young barracuda](#i05367) · [a young deepwater kraken](#i05368) · [a young hraquis](#i05369) · [a young pirahna](#i05370) · [a young regrua](#i05371) · [a young sea turtle](#i05372) · [a young swordfish](#i05373) · [coirnav controller](#i05354) · [Coirnav the Avatar of Water](#i05348) · [Coirnav the Avatar of Water](#i05357) · [Essence of Water](#i05349) · [Fishlord Craiyk](#i05358) · [Fishlord Lezom](#i05359) · [Guardian of Coirnav](#i05350) · [Nrinda of Ice](#i05351) · [Nrinda of Ice](#i05360) · [Pwelon of Vapor](#i05352) · [Pwelon of Vapor](#i05361) · [Vamuil of Water](#i05353) · [Vamuil of Water](#i05362)

## I05363

**a hraquis icefiend** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/powater/a_hraquis_icefiend.lua)

Empty file. No dialogue inferred.

## I05364

**a little frog** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/powater/a_little_frog.lua)

NPC candidates 216068

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'Depop', 1500 \* 1000 |
| event\_combat · 6 | e.joined | stop\_timer 'Depop' |
| event\_combat · 8 | otherwise | set\_timer 'Depop', 1500 \* 1000 |
| event\_timer · 14 | e.timer == 'Depop' | depop |

## I05365

**a regrua waterfiend** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/powater/a_regrua_waterfiend.lua)

Empty file. No dialogue inferred.

## I05355

**a swarm** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/powater/216111.lua)

NPC candidates 216111

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/powater/216111.lua#L3) creatures, feeding, erupts, frenzy, tiny |
| event\_combat · 2>5 | e.joined → which == 1 | spawn2 a\_young\_sea\_turtle · 216064, 0, 0, NPC.X+5, NPC.Y, NPC.Z+5, NPC.Heading • spawn2 a\_young\_sea\_turtle · 216064, 0, 0, NPC.X-5, NPC.Y, NPC.Z+5, NPC.Heading • spawn2 a\_young\_sea\_turtle · 216064, 0, 0, NPC.X+5, NPC.Y+5, NPC.Z+5, NPC.Heading • depop\_with\_timer |
| event\_combat · 2>10 | e.joined → which == 2 | spawn2 a\_little\_frog · 216068, 0, 0, NPC.X+5, NPC.Y, NPC.Z+5, NPC.Heading • spawn2 a\_little\_frog · 216068, 0, 0, NPC.X-5, NPC.Y, NPC.Z+5, NPC.Heading • spawn2 a\_little\_frog · 216068, 0, 0, NPC.X+5, NPC.Y+5, NPC.Z+5, NPC.Heading • depop\_with\_timer |
| event\_combat · 2>15 | e.joined → which == 3 | spawn2 a\_young\_pirahna · 216069, 0, 0, NPC.X+5, NPC.Y, NPC.Z+5, NPC.Heading • spawn2 a\_young\_pirahna · 216069, 0, 0, NPC.X-5, NPC.Y, NPC.Z+5, NPC.Heading • depop\_with\_timer |
| event\_combat · 2>19 | e.joined → which == 4 | spawn2 a\_young\_pirahna · 216069, 0, 0, NPC.X+5, NPC.Y, NPC.Z+5, NPC.Heading • spawn2 a\_young\_pirahna · 216069, 0, 0, NPC.X-5, NPC.Y, NPC.Z+5, NPC.Heading • spawn2 a\_young\_pirahna · 216069, 0, 0, NPC.X-5, NPC.Y+5, NPC.Z+5, NPC.Heading • depop\_with\_timer |
| event\_combat · 2>24 | e.joined → which == 5 | spawn2 a\_young\_barracuda · 216063, 0, 0, NPC.X+5, NPC.Y, NPC.Z+5, NPC.Heading • spawn2 a\_young\_barracuda · 216063, 0, 0, NPC.X-5, NPC.Y, NPC.Z+5, NPC.Heading • spawn2 a\_young\_barracuda · 216063, 0, 0, NPC.X+5, NPC.Y+5, NPC.Z+5, NPC.Heading • spawn2 a\_young\_barracuda · 216063, 0, 0, NPC.X-5, NPC.Y-5, NPC.Z+5, NPC.Heading • depop\_with\_timer |
| event\_combat · 2>30 | e.joined → which == 6 | spawn2 a\_young\_swordfish · 216055, 0, 0, NPC.X+5, NPC.Y, NPC.Z+5, NPC.Heading • spawn2 a\_young\_swordfish · 216055, 0, 0, NPC.X-5, NPC.Y, NPC.Z+5, NPC.Heading • spawn2 a\_young\_swordfish · 216055, 0, 0, NPC.X+5, NPC.Y-5, NPC.Z+5, NPC.Heading • spawn2 a\_young\_swordfish · 216055, 0, 0, NPC.X-5, NPC.Y-5, NPC.Z+5, NPC.Heading • depop\_with\_timer |

## I05356

**a swarm** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/powater/216112.lua)

NPC candidates 216112

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/powater/216112.lua#L3) creatures, feeding, erupts, frenzy, tiny |
| event\_combat · 2>5 | e.joined → which == 1 | spawn2 a\_young\_deepwater\_kraken · 216113, 0, 0, NPC.X+5, NPC.Y, NPC.Z+5, NPC.Heading • spawn2 a\_young\_deepwater\_kraken · 216113, 0, 0, NPC.X-5, NPC.Y, NPC.Z+5, NPC.Heading • spawn2 a\_young\_deepwater\_kraken · 216113, 0, 0, NPC.X+5, NPC.Y+5, NPC.Z+5, NPC.Heading • depop\_with\_timer |
| event\_combat · 2>10 | e.joined → which == 2 | spawn2 a\_young\_hraquis · 216115, 0, 0, NPC.X+5, NPC.Y, NPC.Z+5, NPC.Heading • spawn2 a\_young\_hraquis · 216115, 0, 0, NPC.X-5, NPC.Y, NPC.Z+5, NPC.Heading • spawn2 a\_young\_hraquis · 216115, 0, 0, NPC.X+5, NPC.Y+5, NPC.Z+5, NPC.Heading • depop\_with\_timer |
| event\_combat · 2>15 | e.joined → which == 3 | spawn2 a\_young\_regrua · 216114, 0, 0, NPC.X+5, NPC.Y, NPC.Z+5, NPC.Heading • spawn2 a\_young\_regrua · 216114, 0, 0, NPC.X-5, NPC.Y, NPC.Z+5, NPC.Heading • spawn2 a\_young\_regrua · 216114, 0, 0, NPC.X-5, NPC.Y+5, NPC.Z+5, NPC.Heading • depop\_with\_timer |

## I05366

**a triloun vaporfiend** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/powater/a_triloun_vaporfiend.lua)

Empty file. No dialogue inferred.

## I05367

**a young barracuda** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/powater/a_young_barracuda.lua)

NPC candidates 216063

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'Depop', 1500 \* 1000 |
| event\_combat · 6 | e.joined | stop\_timer 'Depop' |
| event\_combat · 8 | otherwise | set\_timer 'Depop', 1500 \* 1000 |
| event\_timer · 14 | e.timer == 'Depop' | depop |

## I05368

**a young deepwater kraken** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/powater/a_young_deepwater_kraken.lua)

NPC candidates 216113

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'Depop', 1500 \* 1000 |
| event\_combat · 6 | e.joined | stop\_timer 'Depop' |
| event\_combat · 8 | otherwise | set\_timer 'Depop', 1500 \* 1000 |
| event\_timer · 14 | e.timer == 'Depop' | depop |

## I05369

**a young hraquis** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/powater/a_young_hraquis.lua)

NPC candidates 216115

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'Depop', 1500 \* 1000 |
| event\_combat · 6 | e.joined | stop\_timer 'Depop' |
| event\_combat · 8 | otherwise | set\_timer 'Depop', 1500 \* 1000 |
| event\_timer · 14 | e.timer == 'Depop' | depop |

## I05370

**a young pirahna** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/powater/a_young_pirahna.lua)

NPC candidates 216069

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'Depop', 1500 \* 1000 |
| event\_combat · 6 | e.joined | stop\_timer 'Depop' |
| event\_combat · 8 | otherwise | set\_timer 'Depop', 1500 \* 1000 |
| event\_timer · 14 | e.timer == 'Depop' | depop |

## I05371

**a young regrua** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/powater/a_young_regrua.lua)

NPC candidates 216114

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'Depop', 1500 \* 1000 |
| event\_combat · 6 | e.joined | stop\_timer 'Depop' |
| event\_combat · 8 | otherwise | set\_timer 'Depop', 1500 \* 1000 |
| event\_timer · 14 | e.timer == 'Depop' | depop |

## I05372

**a young sea turtle** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/powater/a_young_sea_turtle.lua)

NPC candidates 216064

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'Depop', 1500 \* 1000 |
| event\_combat · 6 | e.joined | stop\_timer 'Depop' |
| event\_combat · 8 | otherwise | set\_timer 'Depop', 1500 \* 1000 |
| event\_timer · 14 | e.timer == 'Depop' | depop |

## I05373

**a young swordfish** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/powater/a_young_swordfish.lua)

NPC candidates 216055

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'Depop', 1500 \* 1000 |
| event\_combat · 6 | e.joined | stop\_timer 'Depop' |
| event\_combat · 8 | otherwise | set\_timer 'Depop', 1500 \* 1000 |
| event\_timer · 14 | e.timer == 'Depop' | depop |

## I05354

**coirnav controller** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/powater/%2523coirnav_controller.lua)

Empty file. No dialogue inferred.

## I05348

**Coirnav the Avatar of Water** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/powater/%2523Coirnav_the_Avatar_of_Water.lua)

Empty file. No dialogue inferred.

## I05357

**Coirnav the Avatar of Water** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/powater/Coirnav_the_Avatar_of_Water.lua)

Empty file. No dialogue inferred.

## I05349

**Essence of Water** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/powater/%2523Essence_of_Water.lua)

Empty file. No dialogue inferred.

## I05358

**Fishlord Craiyk** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/powater/Fishlord_Craiyk.lua)

Empty file. No dialogue inferred.

## I05359

**Fishlord Lezom** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/powater/Fishlord_Lezom.lua)

Empty file. No dialogue inferred.

## I05350

**Guardian of Coirnav** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/powater/%2523Guardian_of_Coirnav.lua)

Empty file. No dialogue inferred.

## I05351

**Nrinda of Ice** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/powater/%2523Nrinda_of_Ice.lua)

Empty file. No dialogue inferred.

## I05360

**Nrinda of Ice** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/powater/Nrinda_of_Ice.lua)

Empty file. No dialogue inferred.

## I05352

**Pwelon of Vapor** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/powater/%2523Pwelon_of_Vapor.lua)

Empty file. No dialogue inferred.

## I05361

**Pwelon of Vapor** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/powater/Pwelon_of_Vapor.lua)

Empty file. No dialogue inferred.

## I05353

**Vamuil of Water** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/powater/%2523Vamuil_of_Water.lua)

Empty file. No dialogue inferred.

## I05362

**Vamuil of Water** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/powater/Vamuil_of_Water.lua)

Empty file. No dialogue inferred.

