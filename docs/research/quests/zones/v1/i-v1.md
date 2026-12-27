# v1 · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a black reaver](#i07677) · [a black reaver](#i07678) · [a black reaver](#i07679) · [a black reaver](#i07680) · [a bloated drogan spider](#i07706) · [a deadly drogan spider](#i07707) · [a diseased baby spider](#i07708) · [a drogan spider](#i07709) · [A Fierce Drogan Spider](#i07655) · [a fire elemental blazemaster](#i07710) · [a fire elemental raider](#i07711) · [a fire goblin scout](#i07712) · [a fire sprite](#i07713) · [a fog golem](#i07714) · [a gnoll prisoner](#i07674) · [a goblin blood ritualist](#i07715) · [a goblin bone caller](#i07716) · [a goblin bone caster](#i07717) · [a goblin bone knight](#i07718) · [a goblin bone ritualist](#i07719) · [a goblin bone trooper](#i07720) · [a goblin cave guardian](#i07721) · [a goblin cave lord](#i07722) · [a goblin cavehunter](#i07723) · [a goblin death ritualist](#i07724) · [a goblin dirt criminal](#i07725) · [a goblin dirt defender](#i07726) · [a goblin magic adept](#i07727) · [a goblin slinker](#i07728) · [a goblin stalag trooper](#i07729) · [a goblin stone crook](#i07730) · [a goblin stone mystic](#i07731) · [a goblin stone seer](#i07732) · [a haze golem](#i07733) · [a mighty golem](#i07675) · [a mist golem](#i07734) · [a noxious drogan spider](#i07735) · [a savage drogan spider](#i07676) · [a swift drogan spider](#i07736) · [a vapor golem](#i07737) · [a water elemental invader](#i07738) · [a water elemental wavecrasher](#i07739) · [an air elemental breeze lord](#i07740) · [an air elemental infiltrator](#i07741) · [an army behemoth](#i07742) · [an earth elemental intruder](#i07743) · [an earth elemental rockshaper](#i07744) · [an enraged drogan spider](#i07745) · [Bianca Galbraith](#i07656) · [Blazemaster Arnab](#i07657) · [Boldger Bristlebeard](#i07658) · [Brunnel Kegstander](#i07681) · [Captain Aleeth Zyrv](#i07682) · [Captain Areha Burina](#i07683) · [Celrak Blightblood](#i07659) · [Chieftain Relae Aderi](#i07684) · [Commander Zaerr Ty-Dar](#i07685) · [Daleynn Spiritshadow](#i07660) · [Earthmaster Grundag](#i07661) · [Eejag](#i07686) · [General Lereh Dirr](#i07687) · [Gillamina Garstobidokis](#i07662) · [Gordish Frozenheart](#i07663) · [Kanetheus Forestwalker](#i07664) · [Keeper Dilar Nelune](#i07688) · [Kilidna](#i07689) · [Laura Rako](#i07690) · [Lieutenant Ekiltu Verlor](#i07691) · [Miner Welnik](#i07665) · [Officer Sirrikis Ryktor](#i07692) · [Officer Vacax Rol-Tas](#i07693) · [Pericolo L-Morte](#i07666) · [player](#i07746) · [Private Nylaen Kel-Ther](#i07694) · [Retharg](#i07667) · [Ruathey](#i07695) · [Sidern Delangan](#i07696) · [Sir Lindeal](#i07668) · [Symbell Sunara](#i07697) · [Talontar](#i07669) · [Talwyn Flamecaller](#i07698) · [Tatsujiro the Serene](#i07670) · [Tidemaster Aquinius](#i07671) · [Tizina](#i07699) · [Wayfarers Mercenary Bitral](#i07700) · [Wayfarers Mercenary Elanye](#i07701) · [Wayfarers Mercenary Jeryx](#i07702) · [Wayfarers Mercenary Limann](#i07703) · [Wayfarers Mercenary Varein](#i07704) · [Wayfarers Mercenary Youra](#i07705) · [Windlord Brizoris](#i07672) · [Xeib Darkskies](#i07673)

## I07677

**a black reaver** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/90004.lua)

NPC candidates 90004

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 5 | roll \<= 15 | unique\_spawn Lord\_Ghiosk · 90180, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_death\_complete · 7 | otherwise | spawn2 a\_black\_reaver · 90004, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## I07678

**a black reaver** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/90005.lua)

NPC candidates 90005

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 5 | roll \<= 15 | unique\_spawn #Lord\_Rak\`Ashiir · 90174, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_death\_complete · 7 | otherwise | spawn2 a\_black\_reaver · 90005, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## I07679

**a black reaver** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/90006.lua)

NPC candidates 90006

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 5 | roll \<= 15 | spawn2 which, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_death\_complete · 8 | otherwise | spawn2 a\_black\_reaver · 90192, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## I07680

**a black reaver** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/90192.lua)

NPC candidates 90192

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 5 | roll \<= 15 | unique\_spawn #Neh\`Ashiir · 90184, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_death\_complete · 7 | otherwise | spawn2 a\_black\_reaver · 90192, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## I07706

**a bloated drogan spider** · quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/a_bloated_drogan_spider.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 3 | e.joined | set\_next\_hp\_event 75 |
| callback 12 · 9>10>13>14>16 | e.timer=="check" → math.random(4)==1 → ent:IsClient() → ent:CastToMob().Class == Class.RANGER and damage \> 0 → currclient:GetItemIDAt(Slot.Primary)==62648 | SummonItem ? #62644 • depop\_with\_timer |
| event\_hp · 29 | e.hp\_event == 75 | spawn2 a\_diseased\_baby\_spider · 81166, 0, 0, NPC.X+5, NPC.Y, NPC.Z, NPC.Heading • spawn2 a\_diseased\_baby\_spider · 81166, 0, 0, NPC.X-5, NPC.Y, NPC.Z, NPC.Heading • spawn2 a\_diseased\_baby\_spider · 81166, 0, 0, NPC.X+5, NPC.Y-5, NPC.Z, NPC.Heading • set\_next\_hp\_event 55 |
| event\_hp · 35 | e.hp\_event == 55 | spawn2 a\_diseased\_baby\_spider · 81166, 0, 0, NPC.X+5, NPC.Y, NPC.Z, NPC.Heading • spawn2 a\_diseased\_baby\_spider · 81166, 0, 0, NPC.X-5, NPC.Y, NPC.Z, NPC.Heading • spawn2 a\_diseased\_baby\_spider · 81166, 0, 0, NPC.X+5, NPC.Y-5, NPC.Z, NPC.Heading • set\_next\_hp\_event 30 |
| event\_hp · 41 | e.hp\_event == 30 | spawn2 a\_diseased\_baby\_spider · 81166, 0, 0, NPC.X+5, NPC.Y, NPC.Z, NPC.Heading • spawn2 a\_diseased\_baby\_spider · 81166, 0, 0, NPC.X-5, NPC.Y, NPC.Z, NPC.Heading • spawn2 a\_diseased\_baby\_spider · 81166, 0, 0, NPC.X+5, NPC.Y-5, NPC.Z, NPC.Heading • set\_next\_hp\_event 25 |
| event\_hp · 47 | e.hp\_event == 25 | set\_timer "check", 15000 |
| event\_hp · 55 | npc.valid and npc.NPCTypeID == 81166 | AddToHateList NPC.HateTop, 1 |
| event\_death · - | — | CastSpell 5688, NPC.HateRandom.ID |

## I07707

**a deadly drogan spider** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/a_deadly_drogan_spider.lua)

Empty file. No dialogue inferred.

## I07708

**a diseased baby spider** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/a_diseased_baby_spider.lua)

NPC candidates 81166

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death · - | — | CastSpell 5688, NPC.HateRandom.ID |

## I07709

**a drogan spider** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/a_drogan_spider.lua)

Empty file. No dialogue inferred.

## I07655

**A Fierce Drogan Spider** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/%2523A_Fierce_Drogan_Spider.lua)

Empty file. No dialogue inferred.

## I07710

**a fire elemental blazemaster** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/a_fire_elemental_blazemaster.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 2 | math.random(100) \< 10 | unique\_spawn #Blazemaster\_Arnab · 18010, 0, 0, 183, 1217, 5, 384 |

## I07711

**a fire elemental raider** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/a_fire_elemental_raider.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 2 | math.random(100) \< 10 | unique\_spawn #Blazemaster\_Arnab · 18010, 0, 0, 183, 1217, 5, 384 |

## I07712

**a fire goblin scout** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/a_fire_goblin_scout.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 4>5 | not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(27126) → math.random(100) \< 10 | spawn2 #Scorchfist · 27126, 101, 0, 820, 1270, -77.9, 386 |

## I07713

**a fire sprite** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/a_fire_sprite.lua)

**Inputs** · hail / challenge eejag

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/a_fire_sprite.lua#L3) ignores |
| event\_say · 4 | e.message:findi("challenge eejag") | spawn2 Eejag · 27119, 0, 0, 126, 1789, -42, 0 • depop\_with\_timer |

## I07714

**a fog golem** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/a_fog_golem.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 4 | chance\_spawn \<= 10 | spawn2 #a\_raging\_golem · 90190, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## I07674

**a gnoll prisoner** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/%2523a_gnoll_prisoner.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "help", 150000 |
| event\_timer · 6>7 | e.timer == "help" → math.random(2) == 1 | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/%2523a_gnoll_prisoner.lua#L8) someone, escape, lever · directions |
| event\_timer · 6>9 | e.timer == "help" → otherwise | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/%2523a_gnoll_prisoner.lua#L10) Grrrr, elementals, foolish, quiet, whelp, kill · hunt |

## I07715

**a goblin blood ritualist** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/a_goblin_blood_ritualist.lua)

Empty file. No dialogue inferred.

## I07716

**a goblin bone caller** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/a_goblin_bone_caller.lua)

Empty file. No dialogue inferred.

## I07717

**a goblin bone caster** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/a_goblin_bone_caster.lua)

Empty file. No dialogue inferred.

## I07718

**a goblin bone knight** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/a_goblin_bone_knight.lua)

Empty file. No dialogue inferred.

## I07719

**a goblin bone ritualist** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/a_goblin_bone_ritualist.lua)

Empty file. No dialogue inferred.

## I07720

**a goblin bone trooper** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/a_goblin_bone_trooper.lua)

Empty file. No dialogue inferred.

## I07721

**a goblin cave guardian** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/a_goblin_cave_guardian.lua)

Empty file. No dialogue inferred.

## I07722

**a goblin cave lord** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/a_goblin_cave_lord.lua)

Empty file. No dialogue inferred.

## I07723

**a goblin cavehunter** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/a_goblin_cavehunter.lua)

Empty file. No dialogue inferred.

## I07724

**a goblin death ritualist** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/a_goblin_death_ritualist.lua)

Empty file. No dialogue inferred.

## I07725

**a goblin dirt criminal** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/a_goblin_dirt_criminal.lua)

Empty file. No dialogue inferred.

## I07726

**a goblin dirt defender** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/a_goblin_dirt_defender.lua)

Empty file. No dialogue inferred.

## I07727

**a goblin magic adept** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/a_goblin_magic_adept.lua)

Empty file. No dialogue inferred.

## I07728

**a goblin slinker** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/a_goblin_slinker.lua)

Empty file. No dialogue inferred.

## I07729

**a goblin stalag trooper** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/a_goblin_stalag_trooper.lua)

Empty file. No dialogue inferred.

## I07730

**a goblin stone crook** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/a_goblin_stone_crook.lua)

Empty file. No dialogue inferred.

## I07731

**a goblin stone mystic** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/a_goblin_stone_mystic.lua)

Empty file. No dialogue inferred.

## I07732

**a goblin stone seer** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/a_goblin_stone_seer.lua)

Empty file. No dialogue inferred.

## I07733

**a haze golem** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/a_haze_golem.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 4 | chance\_spawn \<= 10 | spawn2 #a\_raging\_golem · 90190, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## I07675

**a mighty golem** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/%2523a_mighty_golem.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 4 | chance\_spawn \<= 10 | spawn2 #a\_raging\_golem · 90190, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## I07734

**a mist golem** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/a_mist_golem.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 4 | chance\_spawn \<= 10 | spawn2 #a\_raging\_golem · 90190, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## I07735

**a noxious drogan spider** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/a_noxious_drogan_spider.lua)

Empty file. No dialogue inferred.

## I07676

**a savage drogan spider** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/%2523a_savage_drogan_spider.lua)

Empty file. No dialogue inferred.

## I07736

**a swift drogan spider** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/a_swift_drogan_spider.lua)

Empty file. No dialogue inferred.

## I07737

**a vapor golem** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/a_vapor_golem.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 4 | chance\_spawn \<= 10 | spawn2 #a\_raging\_golem · 90190, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## I07738

**a water elemental invader** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/a_water_elemental_invader.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 2 | math.random(100) \< 10 | unique\_spawn #Tidemaster\_Aquinius · 18013, 0, 0, 213, 734, -19, 412 |

## I07739

**a water elemental wavecrasher** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/a_water_elemental_wavecrasher.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 2 | math.random(100) \< 10 | unique\_spawn #Tidemaster\_Aquinius · 18013, 0, 0, 213, 734, -19, 412 |

## I07740

**an air elemental breeze lord** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/an_air_elemental_breeze_lord.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 2 | math.random(100) \< 10 | unique\_spawn #Windlord\_Brizoris · 18007, 0, 0, -53, 1076, 4, 200 |

## I07741

**an air elemental infiltrator** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/an_air_elemental_infiltrator.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 2 | math.random(100) \< 10 | unique\_spawn #Windlord\_Brizoris · 18007, 0, 0, -53, 1076, 4, 200 |

## I07742

**an army behemoth** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/an_army_behemoth.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 4 | chance\_spawn \<= 10 | spawn2 #a\_raging\_golem · 90190, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## I07743

**an earth elemental intruder** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/an_earth_elemental_intruder.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 2 | math.random(100) \< 10 | unique\_spawn #Earthmaster\_Grundag · 18015, 0, 0, -130, 871, -21, 256 |

## I07744

**an earth elemental rockshaper** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/an_earth_elemental_rockshaper.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 2 | math.random(100) \< 10 | unique\_spawn #Earthmaster\_Grundag · 18015, 0, 0, -130, 871, -21, 256 |

## I07745

**an enraged drogan spider** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/an_enraged_drogan_spider.lua)

Empty file. No dialogue inferred.

## I07656

**Bianca Galbraith** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/%2523Bianca_Galbraith.lua)

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 41>43 | e.message:findi("hail") → not player:has\_min\_faction(don.faction.Apprehensive) | [L44 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/%2523Bianca_Galbraith.lua#L44) Bianca, Galbraith, attention, empowered, afraid, kindly, ought · directions, greeting · variable |
| event\_task\_accepted · 55 | e.task\_id == 4793 or e.task\_id == 4794 or e.task\_id == 4795 | SummonItem ? #86006 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07657

**Blazemaster Arnab** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/%2523Blazemaster_Arnab.lua)

NPC candidates 18010

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 900000 |
| event\_timer · - | — | depop |

## I07658

**Boldger Bristlebeard** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/%2523Boldger_Bristlebeard.lua)

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 57>59 | e.message:findi("hail") → not player:has\_min\_faction(don.faction.Apprehensive) | [L60 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/%2523Boldger_Bristlebeard.lua#L60) Boldger, Bristlebeard, attention, empowered, afraid, kindly, ought · directions, greeting · variable |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07681

**Brunnel Kegstander** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Brunnel_Kegstander.lua)

Empty file. No dialogue inferred.

## I07682

**Captain Aleeth Zyrv** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Captain_Aleeth_Zyrv.lua)

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 20>22 | e.message:findi("hail") → not player:has\_min\_faction(don.faction.Indifferent) | [L23 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Captain_Aleeth_Zyrv.lua#L23) Captain, Aleeth, Zyrv, Sniveler, Begone, informally, address, ought, slain, dare · standing, question |
| event\_say · 20>24 | e.message:findi("hail") → player.Level \< 65 | [L25 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Captain_Aleeth_Zyrv.lua#L25) Captain, Aleeth, Zyrv, Begone, experience, direction, qualified, suggests, weakling · standing |
| event\_say · 20>26 | e.message:findi("hail") → otherwise | [L27 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Captain_Aleeth_Zyrv.lua#L27) Captain, Aleeth, Zyrv, endeavors, blackest, recesses, search, frail · variable |
| event\_say · 20>26>29 | e.message:findi("hail") → otherwise → #task\_offers == 0 | [L30 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Captain_Aleeth_Zyrv.lua#L30) requirements, available, shared, group, tasks |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07683

**Captain Areha Burina** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Captain_Areha_Burina.lua)

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 19>21 | e.message:findi("hail") → not player:has\_min\_faction(don.faction.Indifferent) | [L22 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Captain_Areha_Burina.lua#L22) Captain, Areha, Burina, attention, empowered, afraid, kindly, ought · directions, greeting · variable |
| event\_say · 19>23 | e.message:findi("hail") → player.Level \< 65 | [L24 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Captain_Areha_Burina.lua#L24) Captain, Areha, Burina, certainly, difficult, require, admire, appear |
| event\_say · 19>25 | e.message:findi("hail") → otherwise | [L26 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Captain_Areha_Burina.lua#L26) Captain, Areha, Burina, Serve, Firiona, Vie, Norrath's, Keepers, bravery, measure, heart, bows |
| event\_say · 19>25>28 | e.message:findi("hail") → otherwise → #task\_offers == 0 | [L29 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Captain_Areha_Burina.lua#L29) requirements, available, shared, group, tasks |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07659

**Celrak Blightblood** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/%2523Celrak_Blightblood.lua)

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 44>46 | e.message:findi("hail") → not player:has\_min\_faction(don.faction.Apprehensive) | [L47 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/%2523Celrak_Blightblood.lua#L47) Celrak, Blightblood, Sniveler, Begone, informally, address, ought, slain, dare · standing, question |
| event\_task\_accepted · 58 | e.task\_id == 4818 or e.task\_id == 4819 or e.task\_id == 4820 | SummonItem Small sack of Koi Food #36215 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07684

**Chieftain Relae Aderi** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Chieftain_Relae_Aderi.lua)

**Inputs** · hail / help / work / lauded / quest / wyrm / dedication / storm / defend / dragon / break / dormant

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| finish\_t2 · - | — | [L8 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Chieftain_Relae_Aderi.lua#L8) Chieftain, Relae, Aderi, Norrath's, Keepers, Firiona, steadfastness, acknowledges, strengthen, bestowed, greater |
| finish\_t3 · - | — | [L13 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Chieftain_Relae_Aderi.lua#L13) Chieftain, Relae, Aderi, Firiona, Vie, continue, astound, decided, greater, impress |
| finish\_t4\_part1 · - | — | [L18 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Chieftain_Relae_Aderi.lua#L18) \[dedication\] · Chieftain, Relae, Aderi, Norrath's, Keepers, Dark, Reign, Norrath, While, Keeper, dedication, estimation, undermine, efforts · request |
| finish\_t4 · - | — | [L22 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Chieftain_Relae_Aderi.lua#L22) Chieftain, Relae, Aderi, Dark, Reign, Firiona, furthered, strength, efforts, forward, greater · variable |
| finish\_t5\_part1 · - | — | [L27 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Chieftain_Relae_Aderi.lua#L27) \[dragon\] · Chieftain, Relae, Aderi, Gracious, Nest, accomplished, ascertained, certainly, confront, already · gratitude |
| finish\_t5 · - | — | [L32 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Chieftain_Relae_Aderi.lua#L32) Chieftain, Relae, Aderi, Firiona, Use, continue, granting, greatest, wondrous, balance · variable |
| send\_low\_faction\_msg · - | — | [L37 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Chieftain_Relae_Aderi.lua#L37) Chieftain, Relae, Aderi, confidentiality, contributions, certainly, further, aiding · standing · variable |
| send\_low\_level\_msg · - | — | [L41 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Chieftain_Relae_Aderi.lua#L41) Chieftain, Relae, Aderi, certainly, difficult, require, admire, appear |
| has\_faction\_and\_level · 45 | not player:has\_min\_faction(faction) | send\_low\_faction\_msg send\_low\_faction\_msg player |
| has\_faction\_and\_level · 48 | player.level \< level | send\_low\_level\_msg send\_low\_level\_msg player |
| event\_say · 64>69 | e.message:findi("hail") → not player:has\_min\_faction(don.faction.Indifferent) | [L70 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Chieftain_Relae_Aderi.lua#L70) Chieftain, Relae, Aderi, attention, empowered, afraid, kindly, ought · directions, greeting · variable |
| event\_say · 64>71 | e.message:findi("hail") → player.level \< 65 | send\_low\_level\_msg send\_low\_level\_msg player |
| event\_say · 64>73 | e.message:findi("hail") → not player:has\_flag(don.flags.t1.said\_help) or (not player:has\_finished\_t1\_quests() and not player:has\_flag(don.flags.t1.solo\_quests\_hail)) | [L74 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Chieftain_Relae_Aderi.lua#L74) \[help\] · Chieftain, Relae, Aderi, Norrath's, Keepers, acknowledgement, crossroads, protecting, honorable, endeavor · greeting |
| event\_say · 64>75 | e.message:findi("hail") → not player:has\_flag(don.flags.t1.solo\_quests\_hail) or not player:has\_flag(don.flags.t1.group\_mission\_done) | [L76 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Chieftain_Relae_Aderi.lua#L76) Chieftain, Relae, Aderi, News, Tirranun's, Delve, Stillmoon, Temple, Gimblax, Speak, Dilar, Nelune, particular, guidance · request, hunt, directions, greeting · variable |
| event\_say · 64>78 | e.message:findi("hail") → not player:has\_flag(don.flags.t1.complete) or (player.level \< 67 and not player:has\_flag(don.flags.t2.complete)) or player:needs\_aa(don.flags.t1.complete) | [L80 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Chieftain_Relae_Aderi.lua#L80) Chieftain, Relae, Aderi, Firiona, Vie, Dark, Reign, disappear, instantly, instilled, continue, stronger · gratitude |
| event\_say · 64>84 | e.message:findi("hail") → not player:has\_min\_faction(don.faction.Amiable) | send\_low\_faction\_msg send\_low\_faction\_msg player |
| event\_say · 64>86 | e.message:findi("hail") → not player:has\_flag(don.flags.t2.said\_work) or (not player:has\_finished\_t2\_quests() and not player:has\_flag(don.flags.t2.solo\_quests\_hail)) | [L87 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Chieftain_Relae_Aderi.lua#L87) \[work\] · Chieftain, Relae, Aderi, Gimblax, Nylaen, Kel, Ther, delighted, goblins', contact, protect, recover · request, directions · variable |
| event\_say · 64>88 | e.message:findi("hail") → not player:has\_flag(don.flags.t2.solo\_quests\_hail) or not player:has\_flag(don.flags.t2.group\_mission\_done) or not player:has\_flag(don.flags.t2.stone\_fragment) | [L89 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Chieftain_Relae_Aderi.lua#L89) Chieftain, Relae, Aderi, Dilar, Nelune, Ekiltu, Verlor, Emoush, accomplishments, advancement, information, reassurance, challenges · request |
| event\_say · 64>91 | e.message:findi("hail") → not player:has\_flag(don.flags.t2.complete) or player:needs\_aa(don.flags.t2.complete) | finish\_t2 finish\_t2 player |
| event\_say · 64>95 | e.message:findi("hail") → not player:has\_min\_faction(don.faction.HighAmiable) | send\_low\_faction\_msg send\_low\_faction\_msg player |
| event\_say · 64>97 | e.message:findi("hail") → player.level \< 68 | send\_low\_level\_msg send\_low\_level\_msg player |
| event\_say · 64>99 | e.message:findi("hail") → not player:has\_flag(don.flags.t3.hail\_start) or (not player:has\_finished\_t3\_quests() and not player:has\_flag(don.flags.t3.solo\_quests\_hail)) | [L100 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Chieftain_Relae_Aderi.lua#L100) \[lauded\] · Chieftain, Relae, Aderi, Keepers, assistance, importance, interested, recognizes, reputation · gratitude |
| event\_say · 64>102 | e.message:findi("hail") → not player:has\_flag(don.flags.t3.solo\_quests\_hail) or not player:has\_flag(don.flags.t3.group\_mission\_done) or not player:has\_flag(don.flags.t3.goblin\_beads) or not player:has\_flag(don.flags.t3.spider\_spinners) | [L103 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Chieftain_Relae_Aderi.lua#L103) Chieftain, Relae, Aderi, Having, Thundercrest, Isle, Trial, Perseverance, Stillmoon, Temple, Volkara, You'll, Ekiltu, Verlor · request, directions, standing |
| event\_say · 64>105 | e.message:findi("hail") → not player:has\_flag(don.flags.t3.complete) or player:needs\_aa(don.flags.t3.complete) | finish\_t3 finish\_t3 player |
| event\_say · 64>109 | e.message:findi("hail") → not player:has\_min\_faction(don.faction.Kindly) | send\_low\_faction\_msg send\_low\_faction\_msg player |
| event\_say · 64>111 | e.message:findi("hail") → not player:has\_flag(don.flags.t4.sand\_turned\_in) or not player:has\_flag(don.flags.t4.stone\_turned\_in) | [L112 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Chieftain_Relae_Aderi.lua#L112) Chieftain, Relae, Aderi, Every, Nest, Dark, Reign, Norrath, Firiona, Ekiltu, Verlor, Shogurei, Guardian, Sands · request, directions |
| event\_say · 64>114 | e.message:findi("hail") → not player:has\_flag(don.flags.t4.yarlir\_access) or not player:has\_flag(don.flags.t4.yarlir\_fang) | finish\_t4\_part1 finish\_t4\_part1 player |
| event\_say · 64>116 | e.message:findi("hail") → not player:has\_flag(don.flags.t4.complete) or player:needs\_aa(don.flags.t4.complete) | finish\_t4 finish\_t4 player |
| event\_say · 64>120 | e.message:findi("hail") → not player:has\_min\_faction(don.faction.Warmly) | send\_low\_faction\_msg send\_low\_faction\_msg player |
| event\_say · 64>122 | e.message:findi("hail") → not player:has\_flag(don.flags.t5.group\_mission\_done) or not player:has\_flag(don.flags.t5.diseased\_wing) | [L123 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Chieftain_Relae_Aderi.lua#L123) Chieftain, Relae, Aderi, Yar, Lir, Nest, Nest's, Dilar, Nelune, Ekiltu, Verlor, disturbance, interrupted, investigate · request, conflict |
| event\_say · 64>125 | e.message:findi("hail") → not player:has\_flag(don.flags.t5.said\_dragon) or not player:has\_flag(don.flags.t5.vish\_scale) | finish\_t5\_part1 finish\_t5\_part1 player |
| event\_say · 64>127 | e.message:findi("hail") → not player:has\_flag(don.flags.t5.complete) or player:needs\_aa(don.flags.t5.complete) | finish\_t5 finish\_t5 player |
| event\_say · 64>131 | e.message:findi("hail") → otherwise | [L132 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Chieftain_Relae_Aderi.lua#L132) \[break\] · Chieftain, Relae, Aderi, Yar, Lir, Nest, Norrathians, accomplished, information, disturbing, underneath, artifacts · hunt, conflict |
| event\_say · 135>136 | e.message:findi("help") → not player:has\_min\_faction(don.faction.Indifferent) | [L137 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Chieftain_Relae_Aderi.lua#L137) Chieftain, Relae, Aderi, attention, empowered, afraid, kindly, ought · directions, greeting · variable |
| event\_say · 135>138 | e.message:findi("help") → otherwise | [L139 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Chieftain_Relae_Aderi.lua#L139) Chieftain, Relae, Aderi, Nylaen, Kel, Ther, While, Dark, Reign, Lanys, Vyl, Child, Hate, Delvian |
| event\_say · 142>143 | e.message:findi("work") and player:has\_flag(don.flags.t1.solo\_quests\_hail) and player:has\_flag(don.flags.t1.group\_mission\_done) → has\_faction\_and\_level(player, don.faction.Amiable, 65) | [L145 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Chieftain_Relae_Aderi.lua#L145) Chieftain, Relae, Aderi, Tirranun, Dark, Reign, Safe, associations, presumptuous, assistance, bestowed, entrance · directions, gratitude · variable |
| event\_say · 148>149 | e.message:findi("lauded") and player:has\_flag(don.flags.t3.hail\_start) → has\_faction\_and\_level(player, don.faction.HighAmiable, 68) | [L150 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Chieftain_Relae_Aderi.lua#L150) \[quests / wyrms\] · Chieftain, Relae, Aderi, Indeed, Firiona, Vie, Chosen, Tunare, Norrath's, Keepers, Nylaen, Kel, Ther, Areha · directions |
| event\_say · 152>153 | e.message:findi("quest") and player:has\_flag(don.flags.t3.hail\_start) → has\_faction\_and\_level(player, don.faction.HighAmiable, 68) | [L154 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Chieftain_Relae_Aderi.lua#L154) Chieftain, Relae, Aderi, Stillmoon, Temple, Snowfoot, Speak, Nylaen, challenging, information, successful, knowledge, officers · request, directions, conflict |
| event\_say · 156>157 | e.message:findi("wyrm") and player:has\_flag(don.flags.t3.hail\_start) → has\_faction\_and\_level(player, don.faction.HighAmiable, 68) | [L158 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Chieftain_Relae_Aderi.lua#L158) Chieftain, Relae, Aderi, Stillmoon, Temple, Ascent, Rikkukin, Kessdona, Veeshan, Norrath, Firiona, requirement, knowledge, believed |
| event\_say · 160>161 | e.message:findi("dedication") and player:has\_flag(don.flags.t4.sand\_turned\_in) and player:has\_flag(don.flags.t4.stone\_turned\_in) → has\_faction\_and\_level(player, don.faction.Kindly, 68) | [L162 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Chieftain_Relae_Aderi.lua#L162) \[storms\] · Chieftain, Relae, Aderi, Lanys, Vyl, Dark, Reign, Areha, Burina, particularly, challenging, extremely, stronger, lackeys |
| event\_say · 164>165 | e.message:findi("storm") and player:has\_flag(don.flags.t4.sand\_turned\_in) and player:has\_flag(don.flags.t4.stone\_turned\_in) → has\_faction\_and\_level(player, don.faction.Kindly, 68) | [L166 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Chieftain_Relae_Aderi.lua#L166) \[defend\] · Chieftain, Relae, Aderi, Yar, Lir, Nest, However, none-to-pleased, exceedingly, responsible, hospitable, approach · directions |
| event\_say · 168>169 | e.message:findi("defend") and player:has\_flag(don.flags.t4.sand\_turned\_in) and player:has\_flag(don.flags.t4.stone\_turned\_in) → has\_faction\_and\_level(player, don.faction.Kindly, 68) | [L170 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Chieftain_Relae_Aderi.lua#L170) Chieftain, Relae, Aderi, Dark, Reign, Nest, Yar, Lir's, Areha, Burina, opportunity, retrieve, believe, contend · conflict |
| event\_say · 173>174 | e.message:findi("dragon") and player:has\_flag(don.flags.t5.group\_mission\_done) and player:has\_flag(don.flags.t5.diseased\_wing) → has\_faction\_and\_level(player, don.faction.Warmly, 68) | [L175 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Chieftain_Relae_Aderi.lua#L175) Chieftain, Relae, Aderi, Nest, Yar, Lir's, Lir, Speak, Areha, Burina, investigated, confronted, disrupted, unleashed · directions |
| event\_say · 178>179 | e.message:findi("break") and player:has\_flag(don.flags.complete\_hail) → has\_faction\_and\_level(player, don.faction.Warmly, 68) | [L180 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Chieftain_Relae_Aderi.lua#L180) \[dormant curse\] · Chieftain, Relae, Aderi, Yar, Lir, Vishimtar's, Nest, Vishimtar, While, interrupted, destroying, corrupted, creatures, including |
| event\_say · 182>183 | e.message:findi("dormant") and player:has\_flag(don.flags.complete\_hail) → has\_faction\_and\_level(player, don.faction.Warmly, 68) | [L184 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Chieftain_Relae_Aderi.lua#L184) Chieftain, Relae, Aderi, Norrath's, Keepers, responsible, certainly, consider, wouldn't, yourself · question |
| callback 203 · 199>202 | item.valid → item\_id == 57202 | [L204 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Chieftain_Relae_Aderi.lua#L204) Chieftain, Relae, Aderi, Norrath's, Keepers, compensated, throughout, whispers, moving, thanks · gratitude · variable |
| callback 208 · 199>207 | item.valid → item\_id == 57203 | [L209 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Chieftain_Relae_Aderi.lua#L209) Chieftain, Relae, Aderi, You've, contributor, bestowed, become, cause, gifts · variable |
| callback 212 · 199>211 | item.valid → item\_id == 57206 | [L213 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Chieftain_Relae_Aderi.lua#L213) Chieftain, Relae, Aderi, Norrath's, Keepers, Firiona, Vie, succeeded, advanced, failure, beyond, feared |
| callback 217 · 199>216 | item.valid → item\_id == 57204 | [L218 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Chieftain_Relae_Aderi.lua#L218) Chieftain, Relae, Aderi, rewarded, certain, deeds, doubt, heard · variable |
| callback 221 · 199>220 | item.valid → item\_id == 57207 | [L222 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Chieftain_Relae_Aderi.lua#L222) Chieftain, Relae, Aderi, estimation, everyone's, unnoticed, continue, overcome |
| callback 228 · 199>227 | item.valid → item\_id == 57205 | [L229 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Chieftain_Relae_Aderi.lua#L229) Chieftain, Relae, Aderi, Norrath's, Keepers, achievement, doubt, grand, repay, says · directions |
| event\_trade · 199>235 | item.valid → not return\_item | ItemInst ItemInst • QuestReward none · XP 0 · coin |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07685

**Commander Zaerr Ty-Dar** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Commander_Zaerr_Ty-Dar.lua)

**Inputs** · hail / help / work / endeavor / Tirranun / greater(.\*)motive / quest / wyrm / prove / storm / kill / dragon / darkness / dormant

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| finish\_t2 · - | — | [L8 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Commander_Zaerr_Ty-Dar.lua#L8) Commander, Zaerr, Dar, Interesting, Dark, Reign, Lanys, Talk, authorized, abilities, considers, continue, somewhat · standing |
| finish\_t3 · - | — | [L13 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Commander_Zaerr_Ty-Dar.lua#L13) Commander, Zaerr, Dar, Though, Lanys, adequately, returning, yourself, forever, looking · gratitude |
| finish\_t4\_part1 · - | — | [L18 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Commander_Zaerr_Ty-Dar.lua#L18) \[prove\] · Commander, Zaerr, Dar, Shogurei's, Thundercrest, Isles, expectations, deplorable, bestowed, exceeded, believe · directions, question |
| finish\_t4 · - | — | [L22 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Commander_Zaerr_Ty-Dar.lua#L22) Commander, Zaerr, Dar, Lanys, Vyl, Hate, achievements, gratitude, allowed, greater, shan't · standing |
| finish\_t5\_part1 · - | — | [L27 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Commander_Zaerr_Ty-Dar.lua#L27) \[dragon\] · Commander, Zaerr, Dar, While, Nest, ingredients, collecting, annoying, awakened, expected |
| finish\_t5 · - | — | [L32 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Commander_Zaerr_Ty-Dar.lua#L32) Commander, Zaerr, Dar, Child, Hate, Dark, Reign, greatest, tolerate, journey, mortal, offers · directions · variable |
| send\_low\_faction\_msg · - | — | [L37 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Commander_Zaerr_Ty-Dar.lua#L37) Commander, Zaerr, Dar, While, Dark, Reign, Pay, arrogance, stupidity, tolerated, further, measure · trade, conflict, question |
| send\_low\_level\_msg · - | — | [L41 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Commander_Zaerr_Ty-Dar.lua#L41) Commander, Zaerr, Dar, Begone, experience, direction, qualified, suggests, weakling · standing |
| has\_faction\_and\_level · 45 | not player:has\_min\_faction(faction) | send\_low\_faction\_msg send\_low\_faction\_msg player |
| has\_faction\_and\_level · 48 | player.level \< level | send\_low\_level\_msg send\_low\_level\_msg player |
| event\_say · 64>69 | e.message:findi("hail") → not player:has\_min\_faction(don.faction.Indifferent) | [L70 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Commander_Zaerr_Ty-Dar.lua#L70) Commander, Zaerr, Dar, Sniveler, Begone, informally, address, ought, slain, dare · standing, question |
| event\_say · 64>71 | e.message:findi("hail") → player.level \< 65 | send\_low\_level\_msg send\_low\_level\_msg player |
| event\_say · 64>73 | e.message:findi("hail") → not player:has\_flag(don.flags.t1.said\_help) or (not player:has\_finished\_t1\_quests() and not player:has\_flag(don.flags.t1.solo\_quests\_hail)) | [L74 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Commander_Zaerr_Ty-Dar.lua#L74) \[help\] · Commander, Zaerr, Dar, Dark, Reign, Lanys, Vyl, pathetic, possibly, snickers, soldiers, outpost · question |
| event\_say · 64>75 | e.message:findi("hail") → not player:has\_flag(don.flags.t1.solo\_quests\_hail) or not player:has\_flag(don.flags.t1.group\_mission\_done) | [L76 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Commander_Zaerr_Ty-Dar.lua#L76) Commander, Zaerr, Dar, Bah, Vacax, Rol, Tas, Tirranun's, Delve, assignments, challenging, significant, entrusted, obviously · request, directions · variable |
| event\_say · 64>78 | e.message:findi("hail") → not player:has\_flag(don.flags.t1.complete) or (player.level \< 67 and not player:has\_flag(don.flags.t2.complete)) or player:needs\_aa(don.flags.t1.complete) | [L80 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Commander_Zaerr_Ty-Dar.lua#L80) Commander, Zaerr, Dar, Lanys, Vyl, Child, Hate, Dark, Reign, Keepers, improve, instant, risking, entice · gratitude |
| event\_say · 64>84 | e.message:findi("hail") → not player:has\_min\_faction(don.faction.Amiable) | send\_low\_faction\_msg send\_low\_faction\_msg player |
| event\_say · 64>86 | e.message:findi("hail") → not player:has\_flag(don.flags.t2.said\_work) or (not player:has\_finished\_t2\_quests() and not player:has\_flag(don.flags.t2.solo\_quests\_hail)) | [L87 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Commander_Zaerr_Ty-Dar.lua#L87) \[work\] · Commander, Zaerr, Dar, Dark, Reign, Lanys, Vyl, most-feared, surprised, distaste, destiny, insight · gratitude |
| event\_say · 64>88 | e.message:findi("hail") → not player:has\_flag(don.flags.t2.solo\_quests\_hail) or not player:has\_flag(don.flags.t2.group\_mission\_done) or not player:has\_flag(don.flags.t2.stone\_fragment) | [L89 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Commander_Zaerr_Ty-Dar.lua#L89) Commander, Zaerr, Dar, Dark, Reign, Vacax, Aleeth, Zyrv, Emoush, assignments, investigate, challenges, abilities, completed · request |
| event\_say · 64>91 | e.message:findi("hail") → not player:has\_flag(don.flags.t2.complete) or player:needs\_aa(don.flags.t2.complete) | finish\_t2 finish\_t2 player |
| event\_say · 64>95 | e.message:findi("hail") → not player:has\_min\_faction(don.faction.HighAmiable) | send\_low\_faction\_msg send\_low\_faction\_msg player |
| event\_say · 64>97 | e.message:findi("hail") → player.level \< 68 | send\_low\_level\_msg send\_low\_level\_msg player |
| event\_say · 64>99 | e.message:findi("hail") → not player:has\_flag(don.flags.t3.hail\_start) or (not player:has\_finished\_t3\_quests() and not player:has\_flag(don.flags.t3.solo\_quests\_hail)) | [L100 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Commander_Zaerr_Ty-Dar.lua#L100) \[greater motives\] · Commander, Zaerr, Dar, Still, While, Dark, Reign, embarrassing, appropriate, approach, somewhat, greater · question |
| event\_say · 64>102 | e.message:findi("hail") → not player:has\_flag(don.flags.t3.solo\_quests\_hail) or not player:has\_flag(don.flags.t3.group\_mission\_done) or not player:has\_flag(don.flags.t3.goblin\_beads) or not player:has\_flag(don.flags.t3.spider\_spinners) | [L103 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Commander_Zaerr_Ty-Dar.lua#L103) Commander, Zaerr, Dar, Vacax, You'll, Aleeth, Zyrv, Volkara, Tirranun's, Delve, perseverance, expectantly, interesting, particulars · request, directions, gratitude, question |
| event\_say · 64>105 | e.message:findi("hail") → not player:has\_flag(don.flags.t3.complete) or player:needs\_aa(don.flags.t3.complete) | finish\_t3 finish\_t3 player |
| event\_say · 64>109 | e.message:findi("hail") → not player:has\_min\_faction(don.faction.Kindly) | send\_low\_faction\_msg send\_low\_faction\_msg player |
| event\_say · 64>111 | e.message:findi("hail") → not player:has\_flag(don.flags.t4.sand\_turned\_in) or not player:has\_flag(don.flags.t4.stone\_turned\_in) | [L112 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Commander_Zaerr_Ty-Dar.lua#L112) Commander, Zaerr, Dar, Aleeth, Dark, Reign, Shogurei, Guardian, Sands, Thundercrest, Isle, Child, Hate, assignments · directions, warning |
| event\_say · 64>114 | e.message:findi("hail") → not player:has\_flag(don.flags.t4.yarlir\_access) or not player:has\_flag(don.flags.t4.yarlir\_fang) | finish\_t4\_part1 finish\_t4\_part1 player |
| event\_say · 64>116 | e.message:findi("hail") → not player:has\_flag(don.flags.t4.complete) or player:needs\_aa(don.flags.t4.complete) | finish\_t4 finish\_t4 player |
| event\_say · 64>120 | e.message:findi("hail") → not player:has\_min\_faction(don.faction.Warmly) | send\_low\_faction\_msg send\_low\_faction\_msg player |
| event\_say · 64>122 | e.message:findi("hail") → not player:has\_flag(don.flags.t5.group\_mission\_done) or not player:has\_flag(don.flags.t5.diseased\_wing) | [L123 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Commander_Zaerr_Ty-Dar.lua#L123) Commander, Zaerr, Dar, Yar, Lir's, Lir, Nest, Figuring, Officer, Vacax, Aleeth, information, significant, attempting · request, hunt, gratitude, conflict |
| event\_say · 64>125 | e.message:findi("hail") → not player:has\_flag(don.flags.t5.said\_dragon) or not player:has\_flag(don.flags.t5.vish\_scale) | finish\_t5\_part1 finish\_t5\_part1 player |
| event\_say · 64>127 | e.message:findi("hail") → not player:has\_flag(don.flags.t5.complete) or player:needs\_aa(don.flags.t5.complete) | finish\_t5 finish\_t5 player |
| event\_say · 64>131 | e.message:findi("hail") → otherwise | [L132 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Commander_Zaerr_Ty-Dar.lua#L132) \[darkness\] · Commander, Zaerr, Dar, Yar, Lir, Nest, Dark, Reign, disruption, remarkable, darkness, obtained, together · conflict |
| event\_say · 135>136 | e.message:findi("help") → not player:has\_min\_faction(don.faction.Indifferent) | [L137 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Commander_Zaerr_Ty-Dar.lua#L137) Commander, Zaerr, Dar, Sniveler, Begone, informally, address, ought, slain, dare · standing, question |
| event\_say · 135>138 | e.message:findi("help") → otherwise | [L139 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Commander_Zaerr_Ty-Dar.lua#L139) Commander, Zaerr, Dar, Sirrikis, Stillmoon, Temple, ingredients, assistance, collecting, certainty, entertain · conflict, question |
| event\_say · 142>143 | e.message:findi("work") and player:has\_flag(don.flags.t1.solo\_quests\_hail) and player:has\_flag(don.flags.t1.group\_mission\_done) → has\_faction\_and\_level(player, don.faction.Amiable, 65) | [L145 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Commander_Zaerr_Ty-Dar.lua#L145) \[endeavors / Tirranun\] · Commander, Zaerr, Dar, Norrath, Sirrikis, Lereh, Dirr, Tirranun, considered, victorious, endeavors, sensitive, continue · hunt, standing |
| event\_say · 148>149 | e.message:findi("endeavor") and player:has\_flag(don.flags.t2.said\_work) → has\_faction\_and\_level(player, don.faction.Amiable, 65) | [L150 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Commander_Zaerr_Ty-Dar.lua#L150) Commander, Zaerr, Dar, Indeed, Officer, Sirrikis, assignments, challenging, gathering, annoying, complete · conflict |
| event\_say · 152>153 | e.message:findi("Tirranun") and player:has\_flag(don.flags.t2.said\_work) → has\_faction\_and\_level(player, don.faction.Amiable, 65) | [L154 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Commander_Zaerr_Ty-Dar.lua#L154) Commander, Zaerr, Dar, Lanys, Norrath, withstanding, discovered, knowledge, happened, stranger · directions, conflict |
| event\_say · 156>157 | e.message:findi("greater(.\*)motive") and player:has\_flag(don.flags.t2.complete) → has\_faction\_and\_level(player, don.faction.HighAmiable, 68) | [L158 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Commander_Zaerr_Ty-Dar.lua#L158) \[quests / wyrms\] · Commander, Zaerr, Dar, Lanys, Vyl, Unless, Sirrikis, Lereh, Dirr, instructions, contingent, ascending, uncovered, critical · request, question |
| event\_say · 161>162 | e.message:findi("quest") and player:has\_flag(don.flags.t3.hail\_start) → has\_faction\_and\_level(player, don.faction.HighAmiable, 68) | [L163 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Commander_Zaerr_Ty-Dar.lua#L163) Commander, Zaerr, Dar, Stillmoon, Temple, Snowfoot, challenging, contaminate, successful, knowledge, officers · request, conflict |
| event\_say · 165>166 | e.message:findi("wyrm") and player:has\_flag(don.flags.t3.hail\_start) → has\_faction\_and\_level(player, don.faction.HighAmiable, 68) | [L167 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Commander_Zaerr_Ty-Dar.lua#L167) Commander, Zaerr, Dar, Temple, Ascent, Rikkukin, Kessdona, Scales, Sirrikis, knowledge, recovered, prepared, besting, dragons · directions |
| event\_say · 169>170 | e.message:findi("prove") and player:has\_flag(don.flags.t4.sand\_turned\_in) and player:has\_flag(don.flags.t4.stone\_turned\_in) → has\_faction\_and\_level(player, don.faction.Kindly, 68) | [L171 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Commander_Zaerr_Ty-Dar.lua#L171) \[storms\] · Commander, Zaerr, Dar, Lanys, Vyl, Dark, Reign, Lereh, confrontation, employment, difficult, important, continue |
| event\_say · 174>175 | e.message:findi("storm") and player:has\_flag(don.flags.t4.yarlir\_access) → has\_faction\_and\_level(player, don.faction.Kindly, 68) | [L176 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Commander_Zaerr_Ty-Dar.lua#L176) \[kill\] · Commander, Zaerr, Dar, Yar, Lir, Nest, Lereh, responsible, especially, hospitable, indicated, gathered · hunt |
| event\_say · 178>179 | e.message:findi("kill") and player:has\_flag(don.flags.t4.yarlir\_access) → has\_faction\_and\_level(player, don.faction.Kindly, 68) | [L180 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Commander_Zaerr_Ty-Dar.lua#L180) Commander, Zaerr, Dar, Soon, Norrath, Dark, Reign, knowledge, consider, allowed, disrupt, dragons · request, hunt |
| event\_say · 182>183 | e.message:findi("dragon") and player:has\_flag(don.flags.t5.group\_mission\_done) and player:has\_flag(don.flags.t5.diseased\_wing) → has\_faction\_and\_level(player, don.faction.Warmly, 68) | [L184 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Commander_Zaerr_Ty-Dar.lua#L184) Commander, Zaerr, Dar, Nest, Yar, Lir, Lanys, Vyl, Hate, Vishimtar's, embroiled, affected, appeared, glimpse · request, hunt, directions |
| event\_say · 187>188 | e.message:findi("darkness") and player:has\_flag(don.flags.complete\_hail) → has\_faction\_and\_level(player, don.faction.Warmly, 68) | [L189 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Commander_Zaerr_Ty-Dar.lua#L189) \[dormant curse\] · Commander, Zaerr, Dar, Yar, Lir, Vishimtar's, Together, Nest, Vishimtar, interrupted, delightful, incredible, corrupted, creatures |
| event\_say · 191>192 | e.message:findi("dormant") and player:has\_flag(don.flags.complete\_hail) → has\_faction\_and\_level(player, don.faction.Warmly, 68) | [L193 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Commander_Zaerr_Ty-Dar.lua#L193) Commander, Zaerr, Dar, Someone, Nest, Lanys, Vyl, Dark, Reign, indisputably, certainly, complete, wouldn't, yourself · gratitude, question |
| callback 211 · 207>210 | item.valid → item\_id == 57202 | [L212 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Commander_Zaerr_Ty-Dar.lua#L212) Commander, Zaerr, Dar, Succeeded, compensate, perplexed, somewhat, deeds, says · question |
| callback 216 · 207>215 | item.valid → item\_id == 57203 | [L217 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Commander_Zaerr_Ty-Dar.lua#L217) Commander, Zaerr, Dar, Another, reasonable, greatly, healthy, pleases, forces · directions · variable |
| callback 220 · 207>219 | item.valid → item\_id == 57206 | [L221 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Commander_Zaerr_Ty-Dar.lua#L221) Commander, Zaerr, Dar, Norrath's, Keepers, You've, Lanys, Dark, Reign, Continue, satisfying, greatness, painful, service · gratitude |
| callback 225 · 207>224 | item.valid → item\_id == 57204 | [L226 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Commander_Zaerr_Ty-Dar.lua#L226) Commander, Zaerr, Dar, Humph, That's, victorious, juncture, probably, slightly, notable · gratitude |
| callback 229 · 207>228 | item.valid → item\_id == 57207 | [L230 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Commander_Zaerr_Ty-Dar.lua#L230) Commander, Zaerr, Dar, delusions, continue, seething, yourself, someone · gratitude, question |
| callback 236 · 207>235 | item.valid → item\_id == 57205 | [L237 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Commander_Zaerr_Ty-Dar.lua#L237) Commander, Zaerr, Dar, Dark, Reign, accomplishments, compensation, cheated, suggest, coming |
| event\_trade · 207>243 | item.valid → not return\_item | ItemInst ItemInst • QuestReward none · XP 0 · coin |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07660

**Daleynn Spiritshadow** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/%2523Daleynn_Spiritshadow.lua)

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 41>43 | e.message:findi("hail") → not player:has\_min\_faction(don.faction.Apprehensive) | [L44 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/%2523Daleynn_Spiritshadow.lua#L44) Daleynn, Spiritshadow, Sniveler, Begone, informally, address, ought, slain, dare · standing, question |
| event\_task\_accepted · 55 | e.task\_id == 4964 or e.task\_id == 4965 or e.task\_id == 4966 | SummonItem ? #86006 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07661

**Earthmaster Grundag** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/%2523Earthmaster_Grundag.lua)

NPC candidates 18015

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 900000 |
| event\_timer · - | — | depop |

## I07686

**Eejag** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Eejag.lua)

NPC candidates 27119

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity NPC.X-50, NPC.X+50, NPC.Y-50, NPC.Y+50 |
| event\_spawn · - | — | [L3 Shout](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Eejag.lua#L3) Celestial, Fist, challenging, challenger, challenge, crushing, imbecile · question |
| event\_enter · 7 | player:Class() == "Monk" and player.Level \>= 46 | attack player.Name |

## I07687

**General Lereh Dirr** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/General_Lereh_Dirr.lua)

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 19>21 | e.message:findi("hail") → not player:has\_min\_faction(don.faction.Indifferent) | [L22 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/General_Lereh_Dirr.lua#L22) General, Lereh, Dirr, Sniveler, Begone, informally, address, ought, slain, dare · standing, question |
| event\_say · 19>23 | e.message:findi("hail") → player.Level \< 65 | [L24 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/General_Lereh_Dirr.lua#L24) General, Lereh, Dirr, Begone, experience, direction, qualified, suggests, weakling · standing |
| event\_say · 19>25 | e.message:findi("hail") → otherwise | [L26 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/General_Lereh_Dirr.lua#L26) General, Lereh, Dirr, Child, Hate, Norrath, darkness, cloud, lands, reign, says · request |
| event\_say · 19>25>28 | e.message:findi("hail") → otherwise → #task\_offers == 0 | [L29 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/General_Lereh_Dirr.lua#L29) requirements, available, shared, group, tasks |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07662

**Gillamina Garstobidokis** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/%2523Gillamina_Garstobidokis.lua)

**Inputs** · hail / slaughtered / doing here

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/%2523Gillamina_Garstobidokis.lua#L6) \[slaughtered\] · Gillamina, Garstobidokis, Beware, Splitpaw, Poor, slaughtered, adventurer, creatures, elemental, overrun · warning, greeting |
| event\_say · 7 | e.message:findi("slaughtered") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/%2523Gillamina_Garstobidokis.lua#L8) \[doing here\] · elementals, destroyed, happened, intrigue, suppose · question |
| event\_say · 9 | e.message:findi("doing here") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/%2523Gillamina_Garstobidokis.lua#L10) unfortunately, elementals, elemental, question, contain · directions |
| event\_trade · 17 | ? #55995 + ? #55993 + ? #55992 + ? #55994 | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/%2523Gillamina_Garstobidokis.lua#L18) Remarkable, Safe, promised, travels, reward, study, wait · gratitude • SummonItem ? #71271 • AddEXP 500000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07663

**Gordish Frozenheart** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/%2523Gordish_Frozenheart.lua)

**Inputs** · hail / see those

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 36>38 | e.message:findi("hail") → not player:has\_min\_faction(don.faction.Apprehensive) | [L39 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/%2523Gordish_Frozenheart.lua#L39) Gordish, Frozenheart, attention, empowered, afraid, kindly, ought · directions, greeting · variable |
| event\_say · 36>40 | e.message:findi("hail") → player.GM or don.is\_nest\_unlocked() | [L41 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/%2523Gordish_Frozenheart.lua#L41) \[see those\] · Gordish, Frozenheart, available, seventeen, friends, instead, jobs · question |
| event\_say · 47>49 | e.message:findi("see those") → not player:has\_min\_faction(don.faction.Apprehensive) | [L50 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/%2523Gordish_Frozenheart.lua#L50) Gordish, Frozenheart, attention, empowered, afraid, kindly, ought · directions, greeting · variable |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07664

**Kanetheus Forestwalker** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/%2523Kanetheus_Forestwalker.lua)

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 45>47 | e.message:findi("hail") → not player:has\_min\_faction(don.faction.Apprehensive) | [L48 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/%2523Kanetheus_Forestwalker.lua#L48) Kanetheus, Forestwalker, attention, empowered, afraid, kindly, ought · directions, greeting · variable |
| event\_task\_accepted · 59 | e.task\_id == 4815 or e.task\_id == 4816 or e.task\_id == 4817 | SummonItem Small sack of Koi Food #36215 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07688

**Keeper Dilar Nelune** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Keeper_Dilar_Nelune.lua)

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 18>20 | e.message:findi("hail") → not player:has\_min\_faction(don.faction.Indifferent) | [L21 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Keeper_Dilar_Nelune.lua#L21) Keeper, Dilar, Nelune, attention, empowered, afraid, kindly, ought · directions, greeting · variable |
| event\_say · 18>22 | e.message:findi("hail") → player.Level \< 65 | [L23 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Keeper_Dilar_Nelune.lua#L23) Keeper, Dilar, Nelune, certainly, difficult, require, admire, appear |
| event\_say · 18>24 | e.message:findi("hail") → otherwise | [L25 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Keeper_Dilar_Nelune.lua#L25) Keeper, Dilar, Nelune, Chieftain, Aderi's, Norrath, expectations, perform, threat, light, races · request |
| event\_say · 18>24>27 | e.message:findi("hail") → otherwise → #task\_offers == 0 | [L28 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Keeper_Dilar_Nelune.lua#L28) requirements, available, shared, group, tasks |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07689

**Kilidna** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Kilidna.lua)

**Inputs** · hail \| shadowknight\_epic \| 9

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | qglobals\["shadowknight\_epic"\] == "9" and e.message:findi("hail") | [L4 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Kilidna.lua#L4) Slowly, Lhranc, deteriorate, defeated, powerful, becomes, screams • AddToHateList player, 1 |

## I07690

**Laura Rako** · trade, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Laura_Rako.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 14 | ? #56010 | SummonItem ? #56010 • spawn2 High\_Priestess\_Shima · 27128, 0, 0, 113, 1672, 56, 462 • spawn2 A\_Plasmatic\_Priest · 27129, 0, 0, 132, 1669, 55, 0 • spawn2 A\_Plasmatic\_Priest · 27129, 0, 0, 89, 1672, 55, 40 • spawn2 A\_Plasmatic\_Priestess · 27130, 0, 0, 113, 1650, 56, 502 • spawn2 A\_Plasmatic\_Priestess · 27130, 0, 0, 95, 1706, 54, 206 • spawn2 A\_Plasmatic\_Priestess · 27130, 0, 0, 125, 1709, 55, 274 • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07691

**Lieutenant Ekiltu Verlor** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Lieutenant_Ekiltu_Verlor.lua)

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 20>22 | e.message:findi("hail") → not player:has\_min\_faction(don.faction.Indifferent) | [L23 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Lieutenant_Ekiltu_Verlor.lua#L23) Lieutenant, Ekiltu, Verlor, attention, empowered, afraid, kindly, ought · directions, greeting · variable |
| event\_say · 20>24 | e.message:findi("hail") → player.Level \< 65 | [L25 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Lieutenant_Ekiltu_Verlor.lua#L25) Lieutenant, Ekiltu, Verlor, certainly, difficult, require, admire, appear |
| event\_say · 20>26 | e.message:findi("hail") → otherwise | [L27 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Lieutenant_Ekiltu_Verlor.lua#L27) Lieutenant, Ekiltu, Verlor, Norrath's, Keepers, Firiona, Vie, challenges, faithful, greatest, prove, worth |
| event\_say · 20>26>29 | e.message:findi("hail") → otherwise → #task\_offers == 0 | [L30 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Lieutenant_Ekiltu_Verlor.lua#L30) requirements, available, shared, group, tasks |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07665

**Miner Welnik** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/%2523Miner_Welnik.lua)

Empty file. No dialogue inferred.

## I07692

**Officer Sirrikis Ryktor** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Officer_Sirrikis_Ryktor.lua)

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 11>13 | e.message:findi("hail") → not player:has\_min\_faction(don.faction.Indifferent) | [L14 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Officer_Sirrikis_Ryktor.lua#L14) Officer, Sirrikis, Ryktor, Sniveler, Begone, informally, address, ought, slain, dare · standing, question |
| event\_say · 11>15 | e.message:findi("hail") → player.Level \< 65 | [L16 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Officer_Sirrikis_Ryktor.lua#L16) Officer, Sirrikis, Ryktor, Begone, experience, direction, qualified, suggests, weakling · standing |
| event\_say · 11>17 | e.message:findi("hail") → otherwise | [L25 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Officer_Sirrikis_Ryktor.lua#L25) Officer, Sirrikis, Ryktor, Dark, Reign, someday, higher, myself, place, ranks · directions |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07693

**Officer Vacax Rol-Tas** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Officer_Vacax_Rol-Tas.lua)

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 18>20 | e.message:findi("hail") → not player:has\_min\_faction(don.faction.Indifferent) | [L21 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Officer_Vacax_Rol-Tas.lua#L21) Officer, Vacax, Rol, Tas, Sniveler, Begone, informally, address, ought, slain, dare · standing, question |
| event\_say · 18>22 | e.message:findi("hail") → player.Level \< 65 | [L23 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Officer_Vacax_Rol-Tas.lua#L23) Officer, Vacax, Rol, Tas, Begone, experience, direction, qualified, suggests, weakling · standing |
| event\_say · 18>24 | e.message:findi("hail") → otherwise | [L25 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Officer_Vacax_Rol-Tas.lua#L25) Officer, Vacax, Rol, Tas, Pledge, Lanys, Vyl, allegiance, overcome, prevail, indeed, laughs |
| event\_say · 18>24>27 | e.message:findi("hail") → otherwise → #task\_offers == 0 | [L28 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Officer_Vacax_Rol-Tas.lua#L28) requirements, available, shared, group, tasks |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07666

**Pericolo L-Morte** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/%2523Pericolo_L-Morte.lua)

**Inputs** · hail / see those

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 36>38 | e.message:findi("hail") → not player:has\_min\_faction(don.faction.Apprehensive) | [L39 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/%2523Pericolo_L-Morte.lua#L39) Pericolo, Morte, Sniveler, Begone, informally, address, ought, slain, dare · standing, question |
| event\_say · 36>40 | e.message:findi("hail") → player.GM or don.is\_nest\_unlocked() | [L41 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/%2523Pericolo_L-Morte.lua#L41) \[see those\] · Pericolo, Morte, 18, accomplish, challenge, greater, require, force |
| event\_say · 47>49 | e.message:findi("see those") → not player:has\_min\_faction(don.faction.Apprehensive) | [L50 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/%2523Pericolo_L-Morte.lua#L50) Pericolo, Morte, attention, empowered, afraid, kindly, ought · directions, greeting · variable |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07746

**player** · shared, empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/player.lua)

Empty file. No dialogue inferred.

## I07694

**Private Nylaen Kel-Ther** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Private_Nylaen_Kel-Ther.lua)

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 12>14 | e.message:findi("hail") → not player:has\_min\_faction(don.faction.Indifferent) | [L15 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Private_Nylaen_Kel-Ther.lua#L15) Private, Nylaen, Kel, Ther, attention, empowered, afraid, kindly, ought · directions, greeting · variable |
| event\_say · 12>16 | e.message:findi("hail") → player.Level \< 65 | [L17 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Private_Nylaen_Kel-Ther.lua#L17) Private, Nylaen, Kel, Ther, certainly, difficult, require, admire, appear |
| event\_say · 12>18 | e.message:findi("hail") → otherwise | [L28 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Private_Nylaen_Kel-Ther.lua#L28) Private, Nylaen, Kel, Ther, Norrath's, Keepers, opportunity, greatness, honorable, across, allies |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07667

**Retharg** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/%2523Retharg.lua)

**Inputs** · hail / Farsoth

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | player:GetFaction(NPC) \< 6 → e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/%2523Retharg.lua#L4) \[Farsoth\] · Damn, Farsoth, elementals, invaded, leave, place, lair · standing |
| event\_say · 2>5 | player:GetFaction(NPC) \< 6 → e.message:findi("Farsoth") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/%2523Retharg.lua#L6) Farsoth, Ishva, Mal, Grrrr, elementals, elemental, control, however, mistake |
| event\_say · 8>9>11 | otherwise → e.message:findi("hail") → rand == 2 | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/%2523Retharg.lua#L12) talking, refuse, novel, lump · standing |
| event\_say · 8>9>13 | otherwise → e.message:findi("hail") → otherwise | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/%2523Retharg.lua#L14) breath · standing, conflict, question |

## I07695

**Ruathey** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Ruathey.lua)

Empty file. No dialogue inferred.

## I07696

**Sidern Delangan** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Sidern_Delangan.lua)

Empty file. No dialogue inferred.

## I07668

**Sir Lindeal** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/%2523Sir_Lindeal.lua)

Empty file. No dialogue inferred.

## I07697

**Symbell Sunara** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Symbell_Sunara.lua)

Empty file. No dialogue inferred.

## I07669

**Talontar** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/%2523Talontar.lua)

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 54>56 | e.message:findi("hail") → not player:has\_min\_faction(don.faction.Apprehensive) | [L57 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/%2523Talontar.lua#L57) Talontar, Sniveler, Begone, informally, address, ought, slain, dare · standing, question |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07698

**Talwyn Flamecaller** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Talwyn_Flamecaller.lua)

**Inputs** · final task \| wiz\_epic \| 4 / hail / agree / fluxing rod / gem / rune / ore / powerful item \| 2 / tests / test of intelligence / test of channeling / test of research / test of subtlety

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("final task") and qglobals\["wiz\_epic"\] == "4" | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Talwyn_Flamecaller.lua#L6) Norrath, Place, Luclin, teleportation, achieved, another, essence, highest · request, directions |
| event\_say · 7 | e.message:findi("hail") and player:HasItem(12665) | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Talwyn_Flamecaller.lua#L8) Plane, Discord, Grathnok, Gilforgan, opportunity, undertaking, assistance, discordant, thoroughly · request, directions |
| event\_say · 7>9 | e.message:findi("hail") and player:HasItem(12665) → qglobals\["wiz\_epic20"\] == nil | set\_global "wiz\_epic20", "1", 5, "F" |
| event\_say · 12>13 | e.message:findi("hail") and player:HasItem(14341) → qglobals\["wiz\_epic"\] == nil | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Talwyn_Flamecaller.lua#L14) \[agree\] · Solusek, destruction, destructive, affinity, created, discuss · question · variable • [L14 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Talwyn_Flamecaller.lua#L14) agree • set\_global "wiz\_epic", "1", 5, "F" |
| event\_say · 17>18 | e.message:findi("hail") and player.Class == Class.WIZARD and player.Level \>= 65 → qglobals\["wiz\_epic"\] == nil and qglobals\["wiz\_epic\_pre"\] == nil | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Talwyn_Flamecaller.lua#L19) \[agree\] · Solusek, destruction, destructive, affinity, created, discuss · question · variable • [L19 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Talwyn_Flamecaller.lua#L19) agree • set\_global "wiz\_epic\_pre", "1", 5, "F" |
| event\_say · 17>21 | e.message:findi("hail") and player.Class == Class.WIZARD and player.Level \>= 65 → qglobals\["wiz\_epic\_pre"\] == "5" | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Talwyn_Flamecaller.lua#L22) \[fluxing rod  /  gem  /  rune  /  ore\] · Solusek's, Discord, investigate, abilities, completed, landscape, assemble · request, directions · variable • [L22 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Talwyn_Flamecaller.lua#L22) fluxing • [L22 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Talwyn_Flamecaller.lua#L22) See source • [L22 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Talwyn_Flamecaller.lua#L22) rune • [L22 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Talwyn_Flamecaller.lua#L22) See source • delete\_global "wiz\_epic\_pre" • set\_global "wiz\_epic", "1", 5, "F" |
| event\_say · 17>25 | e.message:findi("hail") and player.Class == Class.WIZARD and player.Level \>= 65 → otherwise | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Talwyn_Flamecaller.lua#L26) \[agree\] · Solusek, destruction, destructive, affinity, created, discuss · question · variable • [L26 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Talwyn_Flamecaller.lua#L26) agree |
| event\_say · 28>29 | e.message:findi("agree") → qglobals\["wiz\_epic\_pre"\] ~= nil | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Talwyn_Flamecaller.lua#L30) \[tests\] · Since, adventuring, yourself, require, combat, proven · standing, question · variable • [L30 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Talwyn_Flamecaller.lua#L30) tests |
| event\_say · 28>31 | e.message:findi("agree") → qglobals\["wiz\_epic"\] == "1" | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Talwyn_Flamecaller.lua#L32) \[fluxing rod  /  gem  /  rune  /  ore\] · Solusek's, Discord, investigate, abilities, completed, landscape, assemble · request, directions · variable • [L32 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Talwyn_Flamecaller.lua#L32) fluxing • [L32 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Talwyn_Flamecaller.lua#L32) See source • [L32 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Talwyn_Flamecaller.lua#L32) rune • [L32 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Talwyn_Flamecaller.lua#L32) See source |
| event\_say · 34 | e.message:findi("fluxing rod") | [L35 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Talwyn_Flamecaller.lua#L35) discordant, discovered, foundation, landscape, carrying · standing |
| event\_say · 36 | e.message:findi("gem") | [L37 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Talwyn_Flamecaller.lua#L37) Fluxing, Luclin, Sun, Revenants, carrying, proclaim, blasted, collect, growing · request, directions |
| event\_say · 38 | e.message:findi("rune") | [L39 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Talwyn_Flamecaller.lua#L39) Fluxing, Terris, Thule, hobgoblins, victim's, believe, carried, minions · directions |
| event\_say · 40 | e.message:findi("ore") | [L41 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Talwyn_Flamecaller.lua#L41) Ruined, City, Dranik, ore-veins, shouldn't, mountain, beneath, fluxing · directions |
| event\_say · 42 | e.message:findi("powerful item") and qglobals.wiz\_epic == "2" | [L43 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Talwyn_Flamecaller.lua#L43) Power, Solusek, abilities, construct, knowledge, dungeons, deepest · request |
| event\_say · 44 | e.message:findi("tests") | [L45 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Talwyn_Flamecaller.lua#L45) Solusek, Through, environments, incantations, intelligence, application, concentrate · request |
| event\_say · 46>47 | e.message:findi("test of intelligence") → qglobals\["wiz\_epic\_pre"\] == "1" and qglobals\["wiz\_test\_intel"\] == nil | [L48 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Talwyn_Flamecaller.lua#L48) Through, intelligent, discovered, beginning, efficient, instructs · request, directions • SummonItem Old Parchment #11197 • set\_global "wiz\_test\_intel", "1", 5, "F" |
| event\_say · 46>51 | e.message:findi("test of intelligence") → qglobals\["wiz\_epic\_pre"\] \> "1" | [L52 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Talwyn_Flamecaller.lua#L52) Waste, successfully, abilities, completed, entrusted, continue |
| event\_say · 54>55 | e.message:findi("test of channeling") → qglobals\["wiz\_epic\_pre"\] == "2" | [L56 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Talwyn_Flamecaller.lua#L56) Prepare, proficiency, channeling, surrounded, themselves, dangerous · directions, standing |
| event\_say · 54>57 | e.message:findi("test of channeling") → qglobals\["wiz\_epic\_pre"\] \> "2" | [L58 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Talwyn_Flamecaller.lua#L58) Waste, successfully, abilities, completed, entrusted, continue |
| event\_say · 60>61 | e.message:findi("test of research") → qglobals\["wiz\_epic\_pre"\] == "3" | [L62 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Talwyn_Flamecaller.lua#L62) conflagration, preservation, contributor, coruscation, desiccation · request, directions |
| event\_say · 60>63 | e.message:findi("test of research") → qglobals\["wiz\_epic\_pre"\] \> "3" | [L64 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Talwyn_Flamecaller.lua#L64) Waste, successfully, abilities, completed, entrusted, continue |
| event\_say · 66>67 | e.message:findi("test of subtlety") → qglobals\["wiz\_epic\_pre"\] == "4" | [L68 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Talwyn_Flamecaller.lua#L68) Steamfont, Yama, Twerik, Anon, Plane, Innovation, non-functional, predicament, recharging, clockwork, battery · request, directions |
| event\_say · 66>69 | e.message:findi("test of subtlety") → qglobals\["wiz\_epic\_pre"\] \> "4" | [L70 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Talwyn_Flamecaller.lua#L70) Waste, successfully, abilities, completed, entrusted, continue |
| event\_trade · 79 | Fluxing Staff #11445 + Fluxing Gem #11448 + Fluxing Rune #11474 + Fluxing Chunk of Ore #11576 | [L80 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Talwyn_Flamecaller.lua#L80) \[powerful item\] · Solusek, Every, Solusek's, Fear, abilities, powerful, rewarded, consume, essence · request · variable • [L80 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Talwyn_Flamecaller.lua#L80) powerful, item • SummonItem Staff of Fluxing Power #11596 • set\_global "wiz\_epic", "2", 5, "F" |
| event\_trade · 83 | Wisp of Pure Flame #11619 | [L84 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Talwyn_Flamecaller.lua#L84) Back, Velious, Retrieve, recruitment, impressive, recruiting, obtained, returned · request, question • SummonItem Wisp of Pure Flame #11619 |
| event\_trade · 83>86 | Wisp of Pure Flame #11619 → qglobals.wiz\_epic == "2" | set\_global "wiz\_epic\_wisp", "1", 5, "F" |
| event\_trade · 89 | Shard of Pure Ice #11599 | [L90 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Talwyn_Flamecaller.lua#L90) Plane, Tranquility, Kalym, possession, attained, handling, retrieve, tapestry • SummonItem Shard of Pure Ice #11599 |
| event\_trade · 89>92 | Shard of Pure Ice #11599 → qglobals.wiz\_epic == "2" | set\_global "wiz\_epic\_shard", "1", 5, "F" |
| event\_trade · 95 | Silken Tapestry Satchel #12596 | [L96 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Talwyn_Flamecaller.lua#L96) Think, differently, previously, familiars, footsteps, fragments · request, hunt, directions, question • set\_global "wiz\_epic\_satchel", "1", 5, "F" • set\_global "wiz\_epic", "4", 5, "F" • delete\_global "wiz\_epic\_wisp" • delete\_global "wiz\_epic\_shard" • SummonItem Silken Tapestry Satchel #12596 |
| event\_trade · 102 | Full Tapestry Satchel #16753 | [L103 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Talwyn_Flamecaller.lua#L103) Talwyn, components, direction, complete, tapestry, quickly • [L104 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Talwyn_Flamecaller.lua#L104) Solusek, portions, avatar, become, needed, final • [L110 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Talwyn_Flamecaller.lua#L110) 5, ability, gained, points • set\_global "wiz\_epic", "5", 5, "F" • delete\_global "wiz\_epic\_satchel" • SummonItem ? #12665 |
| event\_trade · 111 | qglobals\["wiz\_epic20"\] ~= nil and qglobals\["wiz\_epic20"\] \>= "3" and Globe of Discordant Energy #47100 | [L112 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Talwyn_Flamecaller.lua#L112) Without, teleportation, incantation, prevailed, remaining, complete · warning • SummonItem Broken Orb of Discordant Energy #15836 • SummonItem Broken Orb of Discordant Energy #16147 • set\_global "wiz\_epic20", "4", 5, "F" |
| event\_trade · 116 | qglobals\["wiz\_epic20"\] == "4" and Infused Orb of Discordant Energy #16451 + Infused Orb of Discordant Energy #16334 + ? #12665 | [L117 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Talwyn_Flamecaller.lua#L117) Infused, Orbs, Solusek's, Talwyn, Solusek, expectations, assembles, completed, inaudible, surpassed · request, standing • [L121 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Talwyn_Flamecaller.lua#L121) 10, ability, gained, points • SummonItem ? #16576 |
| event\_trade · 122>123 | qglobals\["wiz\_test\_intel"\] ~= nil → qglobals\["wiz\_test\_intel"\] == "1" and Empty Jug #11425 | [L124 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Talwyn_Flamecaller.lua#L124) Excellent, impressing, lifeblood, continue, handling, correct · request, directions • SummonItem Old Parchment #11179 • set\_global "wiz\_test\_intel", "2", 5, "F" |
| event\_trade · 122>127 | qglobals\["wiz\_test\_intel"\] ~= nil → qglobals\["wiz\_test\_intel"\] == "2" and Emerald-Tipped Staff #11419 | [L128 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Talwyn_Flamecaller.lua#L128) Excellent, impressing, lifeblood, continue, handling, correct · request, directions • SummonItem Old Parchment #11044 • set\_global "wiz\_test\_intel", "3", 5, "F" |
| event\_trade · 122>131 | qglobals\["wiz\_test\_intel"\] ~= nil → qglobals\["wiz\_test\_intel"\] == "3" and Meditation Basket #11282 | [L132 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Talwyn_Flamecaller.lua#L132) Excellent, impressing, lifeblood, continue, handling, correct · request, directions • SummonItem Old Parchment #11200 • set\_global "wiz\_test\_intel", "4", 5, "F" |
| event\_trade · 122>135 | qglobals\["wiz\_test\_intel"\] ~= nil → qglobals\["wiz\_test\_intel"\] == "4" and Platinum Token #11433 | [L136 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Talwyn_Flamecaller.lua#L136) Excellent, impressing, lifeblood, continue, handling, correct · request, directions • SummonItem Old Parchment #11148 • set\_global "wiz\_test\_intel", "5", 5, "F" |
| event\_trade · 122>139 | qglobals\["wiz\_test\_intel"\] ~= nil → qglobals\["wiz\_test\_intel"\] == "5" and White Sash #11413 | [L140 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Talwyn_Flamecaller.lua#L140) Excellent, impressing, lifeblood, continue, handling, correct · request, directions • SummonItem Old Parchment #11194 • set\_global "wiz\_test\_intel", "6", 5, "F" |
| event\_trade · 122>143 | qglobals\["wiz\_test\_intel"\] ~= nil → qglobals\["wiz\_test\_intel"\] == "6" and Golden Dagger #11424 | [L144 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Talwyn_Flamecaller.lua#L144) Excellent, impressing, lifeblood, continue, handling, correct · request, directions • SummonItem Old Parchment #11279 • set\_global "wiz\_test\_intel", "7", 5, "F" |
| event\_trade · 122>147 | qglobals\["wiz\_test\_intel"\] ~= nil → qglobals\["wiz\_test\_intel"\] == "7" and Ivory Bone #11436 | [L148 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Talwyn_Flamecaller.lua#L148) Excellent, impressing, lifeblood, continue, handling, correct · request, directions • SummonItem Old Parchment #11166 • set\_global "wiz\_test\_intel", "8", 5, "F" |
| event\_trade · 122>151 | qglobals\["wiz\_test\_intel"\] ~= nil → qglobals\["wiz\_test\_intel"\] == "8" and Red Cloth #11418 | [L152 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Talwyn_Flamecaller.lua#L152) Excellent, impressing, lifeblood, continue, handling, correct · request, directions • SummonItem Old Parchment #11095 • set\_global "wiz\_test\_intel", "9", 5, "F" |
| event\_trade · 122>155 | qglobals\["wiz\_test\_intel"\] ~= nil → qglobals\["wiz\_test\_intel"\] == "9" and Worn Turban #11299 | [L156 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Talwyn_Flamecaller.lua#L156) Excellent, impressing, lifeblood, continue, handling, correct · request, directions • SummonItem Old Parchment #11102 • set\_global "wiz\_test\_intel", "10", 5, "F" |
| event\_trade · 122>159 | qglobals\["wiz\_test\_intel"\] ~= nil → qglobals\["wiz\_test\_intel"\] == "10" and Old Pipe #11412 | [L160 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Talwyn_Flamecaller.lua#L160) Excellent, Test, Intelligence, perseverance, knowledge, puzzles, thought, passed • SummonItem Rune of Greater Desiccation #11439 • delete\_global "wiz\_test\_intel" • set\_global "wiz\_epic\_pre", "2", 5, "F" |
| event\_trade · 165 | qglobals\["wiz\_epic\_pre"\] == "2" and Cursed Talisman #16675 | [L166 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Talwyn_Flamecaller.lua#L166) Test, Channeling, concentration, distractions, accomplish, especially, dangerous • SummonItem Cursed Talisman #16675 • set\_global "wiz\_epic\_pre", "3", 5, "F" |
| event\_trade · 169 | (qglobals\["wiz\_epic\_pre"\] == "3" or qglobals\["wiz\_epic\_pre"\] == "4") and Spell: Electrical Charge #16623 | [L170 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Talwyn_Flamecaller.lua#L170) Test, Research, contributor, parchment, proven, cause, wears • SummonItem Spell: Electrical Charge #16623 • set\_global "wiz\_epic\_pre", "4", 5, "F" |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07670

**Tatsujiro the Serene** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/%2523Tatsujiro_the_Serene.lua)

**Inputs** · hail / radiant crystals / mineral / unlock

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 18>20 | e.message:findi("hail") → clue\_id == don.clue\_item\_ids.scrap\_of\_dark\_cloth | [L21 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/%2523Tatsujiro_the_Serene.lua#L21) Tatsujiro, Serene, Sebilisian, Broodlands, Kunark, Hopefully, examination, interesting, certainly, belonged, bringing · directions, gratitude |
| event\_say · 18>22 | e.message:findi("hail") → clue\_id == don.clue\_item\_ids.deformed\_dragon\_embryo | [L23 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/%2523Tatsujiro_the_Serene.lua#L23) Tatsujiro, Serene, Nest, Whew, Hang, interesting, researcher, unpleasant, waterproof, certainly · directions, gratitude, question |
| event\_say · 18>24 | e.message:findi("hail") → clue\_id == don.clue\_item\_ids.desiccated\_drake\_corpse | [L25 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/%2523Tatsujiro_the_Serene.lua#L25) Tatsujiro, Serene, Whatever, devastating, magnificent, relatively, structures, understand · gratitude, question |
| event\_say · 18>26 | e.message:findi("hail") → clue\_id == don.clue\_item\_ids.shattered\_draconic\_symbol | [L27 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/%2523Tatsujiro_the_Serene.lua#L27) Tatsujiro, Serene, Broodlands, Judging, disk-shaped, electricity, investigate, protective, carefully · gratitude |
| event\_say · 18>28 | e.message:findi("hail") → clue\_id == don.clue\_item\_ids.dark\_dragon\_scale | [L29 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/%2523Tatsujiro_the_Serene.lua#L29) Tatsujiro, Serene, Yar, Lir, Another, Hopefully, researchers, partially, somewhere, bringing, discover · gratitude, greeting, question |
| event\_say · 18>30 | e.message:findi("hail") → otherwise | [L31 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/%2523Tatsujiro_the_Serene.lua#L31) \[radiant crystals\] · Tatsujiro, Serene, Norrath's, Keepers, collecting, assembled, equipment, crystals, fighting · request, greeting · variable |
| event\_say · 33 | e.message:findi("radiant crystals") | [L34 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/%2523Tatsujiro_the_Serene.lua#L34) \[mineral\] · Tatsujiro, Serene, Adventurers, Yet, Dark, Reign, discovered, originally, properties, resonating, undeniable · directions |
| event\_say · 35 | e.message:findi("mineral") | [L36 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/%2523Tatsujiro_the_Serene.lua#L36) \[unlock\] · Tatsujiro, Serene, Dark, Reign, Hmm, single-minded, consequences, individuals, emanating, foolishly · question |
| event\_say · 37 | e.message:findi("unlock") | [L38 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/%2523Tatsujiro_the_Serene.lua#L38) Tatsujiro, Serene, Danger, alchemical, completing, recruiters, analysis, dragons' · request, directions, gratitude, warning, question · variable |
| event\_trade · 45 | ? #57208 |  |
| event\_trade · 45>47 | ? #57208 → not player:has\_min\_faction(don.faction.Apprehensive) | [L48 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/%2523Tatsujiro_the_Serene.lua#L48) Tatsujiro, Serene, Norrath's, Keepers, standing, accept, sorry, token, says · variable • [L49 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/%2523Tatsujiro_the_Serene.lua#L49) variable • SummonItem ? #57208 |
| event\_trade · 45>51 | ? #57208 → otherwise | [L52 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/%2523Tatsujiro_the_Serene.lua#L52) Tatsujiro, Serene, Norrathians, appreciated, track, keep, says, work · variable • QuestReward faction { don.faction\_id.good, 20 } |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07671

**Tidemaster Aquinius** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/%2523Tidemaster_Aquinius.lua)

NPC candidates 18013

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 900000 |
| event\_timer · - | — | depop |

## I07699

**Tizina** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Tizina.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 5 | gold 50 | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Tizina.lua#L6) Since, Tarn, Visilin, Highkeep, bloodstone, library, gloves, given, magic · request, trade • SummonItem Enchanted Gloves #2354 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07700

**Wayfarers Mercenary Bitral** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Wayfarers_Mercenary_Bitral.lua)

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 16>18 | e.message:findi("hail") → not player:has\_min\_faction(don.faction.Indifferent) | [L19 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Wayfarers_Mercenary_Bitral.lua#L19) Wayfarers, Mercenary, Bitral, Norrath's, Keepers, Firiona, Vie, association, benefit, myself, can't, noble · trade |
| event\_say · 16>21 | e.message:findi("hail") → otherwise | [L22 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Wayfarers_Mercenary_Bitral.lua#L22) Wayfarers, Mercenary, Bitral, Norrath's, Keepers, understand, desire, hearts, happy, says |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07701

**Wayfarers Mercenary Elanye** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Wayfarers_Mercenary_Elanye.lua)

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 16>18 | e.message:findi("hail") → not player:has\_min\_faction(don.faction.Indifferent) | [L19 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Wayfarers_Mercenary_Elanye.lua#L19) Wayfarers, Mercenary, Elanye, Firiona, Vie, interested, followers, audience, becoming, looking · trade |
| event\_say · 16>21 | e.message:findi("hail") → otherwise | [L22 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Wayfarers_Mercenary_Elanye.lua#L22) Wayfarers, Mercenary, Elanye, Norrath's, Keepers, acquainted, interested, speaking, gotten, i've |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07702

**Wayfarers Mercenary Jeryx** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Wayfarers_Mercenary_Jeryx.lua)

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 16>18 | e.message:findi("hail") → not player:has\_min\_faction(don.faction.Indifferent) | [L19 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Wayfarers_Mercenary_Jeryx.lua#L19) Wayfarers, Mercenary, Jeryx, crusaders, probably, errands, dark, says · question |
| event\_say · 16>21 | e.message:findi("hail") → otherwise | [L22 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Wayfarers_Mercenary_Jeryx.lua#L22) Wayfarers, Mercenary, Jeryx, Dark, Reign, probably, nothing, speak, i've, says · directions |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07703

**Wayfarers Mercenary Limann** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Wayfarers_Mercenary_Limann.lua)

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Wayfarers_Mercenary_Limann.lua#L8) Wayfarers, Mercenary, Limann, Dark, Reign, favorable, relations, bringing, continue, forever · request, trade |
| event\_trade · 14 | ? #57209 | [L16 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Wayfarers_Mercenary_Limann.lua#L16) Wayfarers, Mercenary, Limann, Dark, Reign, Keeper, suggest, bested, enemy, spice, hear • QuestReward faction { don.faction\_id.evil, 20 } |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07704

**Wayfarers Mercenary Varein** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Wayfarers_Mercenary_Varein.lua)

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 16>18 | e.message:findi("hail") → not player:has\_min\_faction(don.faction.Indifferent) | [L19 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Wayfarers_Mercenary_Varein.lua#L19) Wayfarers, Mercenary, Varein, Feeling, Dark, Reign, brotherhood, understand, certainly, outsider, helping · request, trade, question |
| event\_say · 16>21 | e.message:findi("hail") → otherwise | [L22 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Wayfarers_Mercenary_Varein.lua#L22) Wayfarers, Mercenary, Varein, Dark, Reign, recruits, looking, managed, mention, listen |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07705

**Wayfarers Mercenary Youra** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Wayfarers_Mercenary_Youra.lua)

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Wayfarers_Mercenary_Youra.lua#L8) Wayfarers, Mercenary, Youra, Norrath's, Keepers, Firiona, Vie, convincing, particular, followers, searching, brother · request, directions, trade |
| event\_trade · 14 | ? #57208 | [L16 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/Wayfarers_Mercenary_Youra.lua#L16) Wayfarers, Mercenary, Youra, Keepers, balance, further, helped, cause, tales · directions • QuestReward faction { don.faction\_id.good, 20 } |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07672

**Windlord Brizoris** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/%2523Windlord_Brizoris.lua)

NPC candidates 18007

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 900000 |
| event\_timer · - | — | depop |

## I07673

**Xeib Darkskies** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/%2523Xeib_Darkskies.lua)

**Inputs** · hail / armor / crystal / mineral / unlock

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 18>20 | e.message:findi("hail") → clue\_id == don.clue\_item\_ids.scrap\_of\_dark\_cloth | [L21 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/%2523Xeib_Darkskies.lua#L21) Xeib, Darkskies, Let's, Kunark, Looks, Maybe, Erudite, adventuring, interesting, ceremonial, completely, anything · directions, gratitude |
| event\_say · 18>22 | e.message:findi("hail") → clue\_id == don.clue\_item\_ids.deformed\_dragon\_embryo | [L23 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/%2523Xeib_Darkskies.lua#L23) Xeib, Darkskies, interesting, wide-spread, couldn't, darkness, possibly · gratitude, question |
| event\_say · 18>24 | e.message:findi("hail") → clue\_id == don.clue\_item\_ids.desiccated\_drake\_corpse | [L25 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/%2523Xeib_Darkskies.lua#L25) Xeib, Darkskies, Hah, Norrath, transformation, perfectly, bringing, required, amusing |
| event\_say · 18>26 | e.message:findi("hail") → clue\_id == don.clue\_item\_ids.shattered\_draconic\_symbol | [L27 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/%2523Xeib_Darkskies.lua#L27) Xeib, Darkskies, Broodlands, Usually, interesting, definitely, barrier, dragons, closer · gratitude |
| event\_say · 18>28 | e.message:findi("hail") → clue\_id == don.clue\_item\_ids.dark\_dragon\_scale | [L29 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/%2523Xeib_Darkskies.lua#L29) Xeib, Darkskies, appreciated, fascinating, immediately, necromancer, necromantic · conflict, question |
| event\_say · 18>30 | e.message:findi("hail") → otherwise | [L31 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/%2523Xeib_Darkskies.lua#L31) \[armor\] · Xeib, Darkskies, Pathetic, Dark, Reign, necessitate, scratched, fighting, roadside, survived · request, standing, question · variable |
| event\_say · 33 | e.message:findi("armor") | [L34 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/%2523Xeib_Darkskies.lua#L34) \[ebon crystals\] · Xeib, Darkskies, Dark, Unfortunately, Commander, Zaerr, Dar, Hmmm, Although, requisitions, favorable, approval, crystals, replaced · request, conflict |
| event\_say · 35 | e.message:findi("crystal") | [L36 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/%2523Xeib_Darkskies.lua#L36) \[mineral\] · Xeib, Darkskies, Adventurers, Yet, Norrath's, Keepers, discovered, originally, properties, resonating, undeniable · directions |
| event\_say · 37 | e.message:findi("mineral") | [L38 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/%2523Xeib_Darkskies.lua#L38) \[unlock\] · Xeib, Darkskies, Norrath's, Keepers, Hmm, single-minded, consequences, individuals, emanating, foolishly · directions, question |
| event\_say · 39 | e.message:findi("unlock") | [L40 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/%2523Xeib_Darkskies.lua#L40) Xeib, Darkskies, Dark, Reign, distinguish, resourceful, alchemical, completing, recruiters · request, directions, gratitude · variable |
| event\_trade · 47 | ? #57209 |  |
| event\_trade · 47>49 | ? #57209 → not player:has\_min\_faction(don.faction.Apprehensive) | [L50 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/%2523Xeib_Darkskies.lua#L50) Xeib, Darkskies, Begone, actually, guards, reward, call, says · gratitude, standing, question • [L51 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/%2523Xeib_Darkskies.lua#L51) variable • SummonItem ? #57209 |
| event\_trade · 47>53 | ? #57209 → otherwise | [L54 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/v1/%2523Xeib_Darkskies.lua#L54) Xeib, Darkskies, Expecting, Dark, Reign, applause, however, behalf, chance, effort · question • QuestReward faction { don.faction\_id.evil, 20 } |
| event\_trade · - | — | return\_items NPC, player, e.trade |

