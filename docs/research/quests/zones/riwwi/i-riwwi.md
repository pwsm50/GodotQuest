# riwwi · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a converted laborer](#i05984) · [a darklurch-s corpse](#i05985) · [a famished yunjo](#i05986) · [a hungry stonemite](#i05987) · [a hungry yunjo](#i05988) · [a kyv heartpiercer](#i05989) · [a mastruq decapitator](#i05990) · [a mastruq warfiend](#i05991) · [a mastruq warmedic](#i05992) · [a noc darklurch](#i05993) · [a noc fleshfeaster](#i05994) · [a starved yunjo](#i05995) · [a thirsting yunjo](#i05996) · [an emaciated yunjo](#i05997) · [an enslaved yunjo](#i05979) · [an officiator](#i05980) · [an ukun bloodbeast](#i05998) · [Animal Handler Yluxx](#i05981) · [Animal Trainer Kayzlc](#i05948) · [Controlled Earthmover](#i05949) · [Directed Destroyer](#i05950) · [Dominated Bonecrusher](#i05951) · [Dvax](#i05952) · [Frothing Hynid](#i05953) · [Gibbering Hynid](#i05954) · [Handler Bvekh](#i05955) · [Hexxt Lixx](#i05956) · [Hexxt Nheki](#i05957) · [Hexxt Skazm](#i05958) · [Highest Hills Cragbeast](#i05959) · [Iniba the Confused](#i05960) · [Kayin Wanjala](#i05982) · [keymaster](#i05999) · [Kizki the Slayer](#i05961) · [Manipulated Stoneworker](#i05962) · [Misguided Stoneworker](#i05963) · [Namosa Bubundu](#i05964) · [Narundel Emuen](#i05965) · [Night Watchman Fxi](#i05983) · [Pfaaxle](#i05966) · [Pixtt Kekken](#i05967) · [Pixtt Khark](#i05968) · [Pixtt Kirq](#i05969) · [Pixtt Master Hviqu](#i05970) · [Pixtt Mik](#i05971) · [Pixtt Uxnikk](#i05972) · [player](#i06000) · [Qiz](#i05973) · [Ranguali](#i05974) · [Taskmistress Krisz](#i05975) · [Turlini](#i05976) · [Viqu the Blindeye](#i05977) · [Xnoz](#i05978)

## I05984

**a converted laborer** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/a_converted_laborer.lua)

NPC candidates 282017, 282018, 282015, 282038

See the source for control flow or shared behavior.

## I05985

**a darklurch-s corpse** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/a_darklurch-s_corpse.lua)

Empty file. No dialogue inferred.

## I05986

**a famished yunjo** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/a_famished_yunjo.lua)

Empty file. No dialogue inferred.

## I05987

**a hungry stonemite** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/a_hungry_stonemite.lua)

Empty file. No dialogue inferred.

## I05988

**a hungry yunjo** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/a_hungry_yunjo.lua)

Empty file. No dialogue inferred.

## I05989

**a kyv heartpiercer** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/a_kyv_heartpiercer.lua)

NPC candidates 282059, 282037, 282053

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_next\_hp\_event 45 |
| event\_hp · 7 | e.hp\_event == 45 | set\_timer "casting", 20 \* 1000 • set\_next\_inc\_hp\_event 45 |
| event\_hp · 10 | e.inc\_hp\_event == 45 | stop\_timer "casting" • set\_next\_hp\_event 45 |
| event\_timer · 17>19 | e.timer == "casting" → roll \>= 50 | [L20 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/a_kyv_heartpiercer.lua#L20) releases, arrows, volley • set\_timer "casting", 20 \* 1000 |
| event\_timer · 17>19>22 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 1 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |
| event\_timer · 17>19>24 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 2 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |
| event\_timer · 17>19>27 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 3 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |
| event\_timer · 17>19>31 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 4 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |
| event\_timer · 17>19>36 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 5 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |
| event\_timer · 17>19>42 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 6 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |

## I05990

**a mastruq decapitator** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/a_mastruq_decapitator.lua)

NPC candidates 282051, 282054, 282013

See the source for control flow or shared behavior.

## I05991

**a mastruq warfiend** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/a_mastruq_warfiend.lua)

NPC candidates 282036, 282042, 282020, 282033, 282030

See the source for control flow or shared behavior.

## I05992

**a mastruq warmedic** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/a_mastruq_warmedic.lua)

NPC candidates 282109

See the source for control flow or shared behavior.

## I05993

**a noc darklurch** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/a_noc_darklurch.lua)

NPC candidates 282012, 282010, 282021, 282022, 282011

See the source for control flow or shared behavior.

## I05994

**a noc fleshfeaster** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/a_noc_fleshfeaster.lua)

NPC candidates 282023, 282039, 282028, 282027, 282025

See the source for control flow or shared behavior.

## I05995

**a starved yunjo** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/a_starved_yunjo.lua)

Empty file. No dialogue inferred.

## I05996

**a thirsting yunjo** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/a_thirsting_yunjo.lua)

Empty file. No dialogue inferred.

## I05997

**an emaciated yunjo** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/an_emaciated_yunjo.lua)

Empty file. No dialogue inferred.

## I05979

**an enslaved yunjo** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/%2523an_enslaved_yunjo.lua)

Empty file. No dialogue inferred.

## I05980

**an officiator** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/%2523an_officiator.lua)

Empty file. No dialogue inferred.

## I05998

**an ukun bloodbeast** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/an_ukun_bloodbeast.lua)

NPC candidates 282052, 282014

See the source for control flow or shared behavior.

## I05981

**Animal Handler Yluxx** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/Animal_Handler_Yluxx.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | spawn2 282122, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 |
| event\_spawn · - | — | spawn2 282123, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 |
| event\_signal · 9 | e.signal == 1 | spawn2 282122, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 |
| event\_signal · 12 | e.signal == 2 | spawn2 282123, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 |

## I05948

**Animal Trainer Kayzlc** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/%2523Animal_Trainer_Kayzlc.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | spawn2 282120, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 |
| event\_spawn · - | — | spawn2 282121, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 |
| event\_signal · 9 | e.signal == 1 | spawn2 282120, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 |
| event\_signal · 12 | e.signal == 2 | spawn2 282121, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 |

## I05949

**Controlled Earthmover** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/%2523Controlled_Earthmover.lua)

NPC candidates 282071

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | set\_timer "check", 5 \* 1000 |
| event\_combat · 4 | otherwise | stop\_timer "check" |
| callback 13 · 10>14 | e.timer == "check" → ent:IsClient() and ent.X \< -402 or ent.X \> 70 or ent.Y \> 645 or ent.Y \< 475 | [L16 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/%2523Controlled_Earthmover.lua#L16) slaughtered, officiator, allowing, courtesy, observe • MovePC 282, -168, 330, 4.3, 0 • CastSpell 3230, NPC.ID |

## I05950

**Directed Destroyer** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/%2523Directed_Destroyer.lua)

NPC candidates 282086

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | set\_timer "check", 5 \* 1000 |
| event\_combat · 4 | otherwise | stop\_timer "check" |
| callback 13 · 10>14 | e.timer == "check" → ent:IsClient() and ent.X \< -402 or ent.X \> 70 or ent.Y \> 645 or ent.Y \< 475 | [L16 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/%2523Directed_Destroyer.lua#L16) slaughtered, officiator, allowing, courtesy, observe • MovePC 282, -168, 330, 4.3, 0 • CastSpell 3230, NPC.ID |

## I05951

**Dominated Bonecrusher** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/%2523Dominated_Bonecrusher.lua)

NPC candidates 282078

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | set\_timer "check", 5 \* 1000 |
| event\_combat · 4 | otherwise | stop\_timer "check" |
| callback 13 · 10>14 | e.timer == "check" → ent:IsClient() and ent.X \< -402 or ent.X \> 70 or ent.Y \> 645 or ent.Y \< 475 | [L16 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/%2523Dominated_Bonecrusher.lua#L16) slaughtered, officiator, allowing, courtesy, observe • MovePC 282, -168, 330, 4.3, 0 • CastSpell 3230, NPC.ID |

## I05952

**Dvax** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/%2523Dvax.lua)

NPC candidates 282085

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | set\_timer "check", 5 \* 1000 |
| event\_combat · 5 | otherwise | stop\_timer "check" |
| callback 15 · 12>16 | e.timer == "check" → ent:IsClient() and ent.X \< -402 or ent.X \> 70 or ent.Y \> 645 or ent.Y \< 475 | [L18 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/%2523Dvax.lua#L18) slaughtered, officiator, allowing, courtesy, observe • MovePC 282, -168, 330, 4.3, 0 • CastSpell 3230, NPC.ID |
| event\_timer · 25 | e.timer == "shadowstep" | [L34 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/%2523Dvax.lua#L34) reappears, vanishes, quickly, behind, prey |

## I05953

**Frothing Hynid** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/%2523Frothing_Hynid.lua)

NPC candidates 282099

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | set\_timer "check", 5 \* 1000 |
| event\_combat · 4 | otherwise | stop\_timer "check" |
| callback 13 · 10>14 | e.timer == "check" → ent:IsClient() and ent.X \< -402 or ent.X \> 70 or ent.Y \> 645 or ent.Y \< 475 | [L16 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/%2523Frothing_Hynid.lua#L16) slaughtered, officiator, allowing, courtesy, observe • MovePC 282, -168, 330, 4.3, 0 • CastSpell 3230, NPC.ID |

## I05954

**Gibbering Hynid** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/%2523Gibbering_Hynid.lua)

NPC candidates 282100

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | set\_timer "check", 5 \* 1000 |
| event\_combat · 4 | otherwise | stop\_timer "check" |
| callback 13 · 10>14 | e.timer == "check" → ent:IsClient() and ent.X \< -402 or ent.X \> 70 or ent.Y \> 645 or ent.Y \< 475 | [L16 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/%2523Gibbering_Hynid.lua#L16) slaughtered, officiator, allowing, courtesy, observe • MovePC 282, -168, 330, 4.3, 0 • CastSpell 3230, NPC.ID |

## I05955

**Handler Bvekh** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/%2523Handler_Bvekh.lua)

NPC candidates 282101

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | set\_timer "check", 5 \* 1000 |
| event\_combat · 4 | otherwise | stop\_timer "check" |
| callback 13 · 10>14 | e.timer == "check" → ent:IsClient() and ent.X \< -402 or ent.X \> 70 or ent.Y \> 645 or ent.Y \< 475 | [L16 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/%2523Handler_Bvekh.lua#L16) slaughtered, officiator, allowing, courtesy, observe • MovePC 282, -168, 330, 4.3, 0 • CastSpell 3230, NPC.ID |

## I05956

**Hexxt Lixx** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/%2523Hexxt_Lixx.lua)

NPC candidates 282087

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | set\_timer "check", 5 \* 1000 |
| event\_combat · 4 | otherwise | stop\_timer "check" |
| callback 13 · 10>14 | e.timer == "check" → ent:IsClient() and ent.X \< -402 or ent.X \> 70 or ent.Y \> 645 or ent.Y \< 475 | [L16 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/%2523Hexxt_Lixx.lua#L16) slaughtered, officiator, allowing, courtesy, observe • MovePC 282, -168, 330, 4.3, 0 • CastSpell 3230, NPC.ID |

## I05957

**Hexxt Nheki** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/%2523Hexxt_Nheki.lua)

NPC candidates 282084

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | set\_timer "check", 5 \* 1000 |
| event\_combat · 4 | otherwise | stop\_timer "check" |
| callback 13 · 10>14 | e.timer == "check" → ent:IsClient() and ent.X \< -402 or ent.X \> 70 or ent.Y \> 645 or ent.Y \< 475 | [L16 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/%2523Hexxt_Nheki.lua#L16) slaughtered, officiator, allowing, courtesy, observe • MovePC 282, -168, 330, 4.3, 0 • CastSpell 3230, NPC.ID |

## I05958

**Hexxt Skazm** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/%2523Hexxt_Skazm.lua)

NPC candidates 282070

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | set\_timer "check", 5 \* 1000 |
| event\_combat · 4 | otherwise | stop\_timer "check" |
| callback 13 · 10>14 | e.timer == "check" → ent:IsClient() and ent.X \< -402 or ent.X \> 70 or ent.Y \> 645 or ent.Y \< 475 | [L16 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/%2523Hexxt_Skazm.lua#L16) slaughtered, officiator, allowing, courtesy, observe • MovePC 282, -168, 330, 4.3, 0 • CastSpell 3230, NPC.ID |

## I05959

**Highest Hills Cragbeast** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/%2523Highest_Hills_Cragbeast.lua)

NPC candidates 282102

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | set\_timer "check", 5 \* 1000 |
| event\_combat · 4 | otherwise | stop\_timer "check" |
| callback 13 · 10>14 | e.timer == "check" → ent:IsClient() and ent.X \< -402 or ent.X \> 70 or ent.Y \> 645 or ent.Y \< 475 | [L16 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/%2523Highest_Hills_Cragbeast.lua#L16) slaughtered, officiator, allowing, courtesy, observe • MovePC 282, -168, 330, 4.3, 0 • CastSpell 3230, NPC.ID |

## I05960

**Iniba the Confused** · say, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/%2523Iniba_the_Confused.lua)

NPC candidates 282050

**Inputs** · please

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4>5>6 | e.message:findi("please") → player:GetFaction(NPC) \<= 3 → player:GetSkill(67) \> 150 | SummonItem ? #52156 |

## I05982

**Kayin Wanjala** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/Kayin_Wanjala.lua)

NPC candidates 282044

**Inputs** · hail / trouble / punch / situation / escape / help

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 6>7 | player:GetFaction(NPC) \<= 3 → ? #64014 | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/Kayin_Wanjala.lua#L8) Hah, Maybe, Njanu, Dinari, Barindu, relatively, worried, friend, story, ease · gratitude • QuestReward ? #64015 · XP 300000 · coin 0c 0s 0g 0p • Faction Yunjo Slave Resistance #1770 10 • Faction Gladiators of Mata Muram #1771 -5 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_say · 18>19 | player:GetFaction(NPC) \<= 3 → e.message:findi("hail") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/Kayin_Wanjala.lua#L20) \[trouble\] · getting, trouble, always, temper, can't · question |
| event\_say · 18>21 | player:GetFaction(NPC) \<= 3 → e.message:findi("trouble") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/Kayin_Wanjala.lua#L22) \[punch\] · Yeah, Hanging, Gardens, Next, business, whipping, already, ignored, minding |
| event\_say · 18>23 | player:GetFaction(NPC) \<= 3 → e.message:findi("punch") | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/Kayin_Wanjala.lua#L24) \[situations\] · Kayin, Unfortunately, comfortable, situations, sprinting, derisive, laughter |
| event\_say · 18>25 | player:GetFaction(NPC) \<= 3 → e.message:findi("situation") | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/Kayin_Wanjala.lua#L26) \[escape\] · entertainment, destined, ravenous, standing, chances |
| event\_say · 18>27 | player:GetFaction(NPC) \<= 3 → e.message:findi("escape") | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/Kayin_Wanjala.lua#L28) \[help me\] · Tuk, Hrux, Vekxit, Hrm, threatened, animals, escape, friend, killed · hunt, conflict |
| event\_say · 18>29 | player:GetFaction(NPC) \<= 3 → e.message:findi("help") | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/Kayin_Wanjala.lua#L30) Tuk, Hrux, Vexkit, You'll, coliseum, strength, outside, running, escape · request, hunt, conflict |

## I05999

**keymaster** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/keymaster.lua)

NPC candidates 282116

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| start\_cooldown · - | — | set\_data COOLDOWN\_KEY, "1", tostring(RESPAWN\_SECONDS) |
| event\_spawn · - | — | set\_timer TIMER\_NAME, CHECK\_INTERVAL\_MS |
| event\_timer · - | — | is\_item\_on\_ground is\_item\_on\_ground BIC\_ITEM\_ID |
| event\_timer · 56 | not item\_present and not is\_cooldown\_active() | spawn\_random\_ground\_item spawn\_random\_ground\_item BIC\_ITEM\_ID • start\_cooldown start\_cooldown |

## I05961

**Kizki the Slayer** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/%2523Kizki_the_Slayer.lua)

NPC candidates 282076

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | set\_timer "check", 5 \* 1000 |
| event\_combat · 4 | otherwise | stop\_timer "check" |
| callback 13 · 10>14 | e.timer == "check" → ent:IsClient() and ent.X \< -402 or ent.X \> 70 or ent.Y \> 645 or ent.Y \< 475 | [L16 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/%2523Kizki_the_Slayer.lua#L16) slaughtered, officiator, allowing, courtesy, observe • MovePC 282, -168, 330, 4.3, 0 • CastSpell 3230, NPC.ID |

## I05962

**Manipulated Stoneworker** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/%2523Manipulated_Stoneworker.lua)

NPC candidates 282104

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | set\_timer "check", 5 \* 1000 |
| event\_combat · 4 | otherwise | stop\_timer "check" |
| callback 13 · 10>14 | e.timer == "check" → ent:IsClient() and ent.X \< -402 or ent.X \> 70 or ent.Y \> 645 or ent.Y \< 475 | [L16 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/%2523Manipulated_Stoneworker.lua#L16) slaughtered, officiator, allowing, courtesy, observe • MovePC 282, -168, 330, 4.3, 0 • CastSpell 3230, NPC.ID |

## I05963

**Misguided Stoneworker** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/%2523Misguided_Stoneworker.lua)

NPC candidates 282075

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | set\_timer "check", 5 \* 1000 |
| event\_combat · 4 | otherwise | stop\_timer "check" |
| callback 13 · 10>14 | e.timer == "check" → ent:IsClient() and ent.X \< -402 or ent.X \> 70 or ent.Y \> 645 or ent.Y \< 475 | [L16 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/%2523Misguided_Stoneworker.lua#L16) slaughtered, officiator, allowing, courtesy, observe • MovePC 282, -168, 330, 4.3, 0 • CastSpell 3230, NPC.ID |

## I05964

**Namosa Bubundu** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/%2523Namosa_Bubundu.lua)

Empty file. No dialogue inferred.

## I05965

**Narundel Emuen** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/%2523Narundel_Emuen.lua)

NPC candidates 282056

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 5 | ? #67410 | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/%2523Narundel_Emuen.lua#L6) While, Rasnil, disapproval, understand, daughter, granting, moments · request, gratitude • SummonItem ? #67411 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_say · 13 | e.message:findi("hail") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/%2523Narundel_Emuen.lua#L14) Narundel, Rarundel, daughter, nothing, bursts, likes, sorry · standing, question |

## I05983

**Night Watchman Fxi** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/Night_Watchman_Fxi.lua)

NPC candidates 282094

See the source for control flow or shared behavior.

## I05966

**Pfaaxle** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/%2523Pfaaxle.lua)

NPC candidates 282103

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | set\_timer "check", 5 \* 1000 |
| event\_combat · 4 | otherwise | stop\_timer "check" |
| callback 13 · 10>14 | e.timer == "check" → ent:IsClient() and ent.X \< -402 or ent.X \> 70 or ent.Y \> 645 or ent.Y \< 475 | [L16 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/%2523Pfaaxle.lua#L16) slaughtered, officiator, allowing, courtesy, observe • MovePC 282, -168, 330, 4.3, 0 • CastSpell 3230, NPC.ID |

## I05967

**Pixtt Kekken** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/%2523Pixtt_Kekken.lua)

NPC candidates 282058

**Inputs** · hail / dare

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/%2523Pixtt_Kekken.lua#L6) \[dare\] · Taskmistress, Krisz, Wow, doesn't, temper, blade, cross, skill · variable • [L6 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/%2523Pixtt_Kekken.lua#L6) dare |
| event\_say · 7>8>9 | e.message:findi("dare") → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(282115) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(282105) → player.RaidMemberCountInZone \>= TM\_minimum\_players | [L11 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/%2523Pixtt_Kekken.lua#L11) Think, laughs, lesson, teach, goat · question • unique\_spawn #Taskmistress\_Krisz · 282105, 21, 0, -1117, -408, 33, 502 |
| event\_say · 7>8>13 | e.message:findi("dare") → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(282115) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(282105) → otherwise | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/%2523Pixtt_Kekken.lua#L14) There's, reason, stands · variable • [L15 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/%2523Pixtt_Kekken.lua#L15) Taskmistress, Krisz, attention, assemble, attract, groups, least |
| event\_say · 7>17 | e.message:findi("dare") → otherwise | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/%2523Pixtt_Kekken.lua#L18) hasn't, lately, she'll |

## I05968

**Pixtt Khark** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/%2523Pixtt_Khark.lua)

NPC candidates 282072

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | set\_timer "check", 5 \* 1000 |
| event\_combat · 4 | otherwise | stop\_timer "check" |
| callback 13 · 10>14 | e.timer == "check" → ent:IsClient() and ent.X \< -402 or ent.X \> 70 or ent.Y \> 645 or ent.Y \< 475 | [L16 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/%2523Pixtt_Khark.lua#L16) slaughtered, officiator, allowing, courtesy, observe • MovePC 282, -168, 330, 4.3, 0 • CastSpell 3230, NPC.ID |

## I05969

**Pixtt Kirq** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/%2523Pixtt_Kirq.lua)

NPC candidates 282077

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | set\_timer "check", 5 \* 1000 |
| event\_combat · 4 | otherwise | stop\_timer "check" |
| callback 13 · 10>14 | e.timer == "check" → ent:IsClient() and ent.X \< -402 or ent.X \> 70 or ent.Y \> 645 or ent.Y \< 475 | [L16 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/%2523Pixtt_Kirq.lua#L16) slaughtered, officiator, allowing, courtesy, observe • MovePC 282, -168, 330, 4.3, 0 • CastSpell 3230, NPC.ID |

## I05970

**Pixtt Master Hviqu** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/%2523Pixtt_Master_Hviqu.lua)

NPC candidates 282083

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_next\_hp\_event 40 |
| event\_hp · 6 | e.hp\_event == 40 | [L7 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/%2523Pixtt_Master_Hviqu.lua#L7) corrupted, attempts, channel, amulet, power |
| event\_combat · 15 | e.joined | set\_timer "check", 5 \* 1000 |
| event\_combat · 17 | otherwise | stop\_timer "check" |
| callback 26 · 23>27 | e.timer == "check" → ent:IsClient() and ent.X \< -402 or ent.X \> 70 or ent.Y \> 645 or ent.Y \< 475 | [L29 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/%2523Pixtt_Master_Hviqu.lua#L29) slaughtered, officiator, allowing, courtesy, observe • MovePC 282, -168, 330, 4.3, 0 • CastSpell 3230, NPC.ID |

## I05971

**Pixtt Mik** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/%2523Pixtt_Mik.lua)

NPC candidates 282080

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | set\_timer "check", 5 \* 1000 |
| event\_combat · 4 | otherwise | stop\_timer "check" |
| callback 13 · 10>14 | e.timer == "check" → ent:IsClient() and ent.X \< -402 or ent.X \> 70 or ent.Y \> 645 or ent.Y \< 475 | [L16 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/%2523Pixtt_Mik.lua#L16) slaughtered, officiator, allowing, courtesy, observe • MovePC 282, -168, 330, 4.3, 0 • CastSpell 3230, NPC.ID |

## I05972

**Pixtt Uxnikk** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/%2523Pixtt_Uxnikk.lua)

NPC candidates 282057

**Inputs** · hail / dare

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/%2523Pixtt_Uxnikk.lua#L6) \[dare\] · Taskmistress, Krisz, Wow, doesn't, temper, blade, cross, skill · variable • [L6 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/%2523Pixtt_Uxnikk.lua#L6) dare |
| event\_say · 7>8>9 | e.message:findi("dare") → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(282115) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(282105) → player.RaidMemberCountInZone \>= TM\_minimum\_players | [L11 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/%2523Pixtt_Uxnikk.lua#L11) Think, laughs, lesson, teach, goat · question • unique\_spawn #Taskmistress\_Krisz · 282105, 21, 0, -1117, -408, 33, 502 |
| event\_say · 7>8>13 | e.message:findi("dare") → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(282115) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(282105) → otherwise | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/%2523Pixtt_Uxnikk.lua#L14) There's, reason, stands · variable • [L15 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/%2523Pixtt_Uxnikk.lua#L15) Taskmistress, Krisz, attention, assemble, attract, groups, least |
| event\_say · 7>17 | e.message:findi("dare") → otherwise | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/%2523Pixtt_Uxnikk.lua#L18) hasn't, lately, she'll |
| event\_spawn · - | — | set\_timer "emote", 660 \* 1000 |
| event\_timer · 29 | rand == 1 | [L30 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/%2523Pixtt_Uxnikk.lua#L30) Pixtt, Uxnikk, bloodsport, shouts, watch, stay • [L31 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/%2523Pixtt_Uxnikk.lua#L31) Pixtt, Kekken, shouts, stay |
| event\_timer · 32 | rand == 2 | [L33 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/%2523Pixtt_Uxnikk.lua#L33) Pixtt, Uxnikk, shouts, worms, best · question • [L34 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/%2523Pixtt_Uxnikk.lua#L34) Pixtt, Kekken, Don't, shouts, you've, hold, show |
| event\_timer · 35 | rand == 3 | [L36 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/%2523Pixtt_Uxnikk.lua#L36) Pixtt, Uxnikk, warriors, people, shouts, idea, it's • [L37 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/%2523Pixtt_Uxnikk.lua#L37) Pixtt, Kekken, Putting, misery, shouts, favor |
| event\_timer · 38 | rand == 4 | [L39 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/%2523Pixtt_Uxnikk.lua#L39) Pixtt, Uxnikk, disappointment, strangely, bitter, shouts, mouth · question • [L40 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/%2523Pixtt_Uxnikk.lua#L40) Pixtt, Kekken, Vuzcv, cooked, shouts, wasn't · question |
| event\_timer · 41 | rand == 5 | [L42 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/%2523Pixtt_Uxnikk.lua#L42) Pixtt, Uxnikk, listening, screams, shouts, enjoy, pain • [L43 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/%2523Pixtt_Uxnikk.lua#L43) Pixtt, Kekken, beautiful, shouts, music |
| event\_timer · 44 | rand == 6 | [L45 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/%2523Pixtt_Uxnikk.lua#L45) Pixxt, Uxnikk, miserable, mutters, decor, place, drab · question • [L46 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/%2523Pixtt_Uxnikk.lua#L46) Pixtt, Kekken, possibly, imagine, shouts, can't |
| event\_timer · 47 | rand == 7 | [L48 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/%2523Pixtt_Uxnikk.lua#L48) Pixtt, Uxnikk, Let's, shouts, slaves, lives • [L49 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/%2523Pixtt_Uxnikk.lua#L49) Pixtt, Kekken, Mmm, That's, always, shouts |
| event\_timer · 50 | rand == 8 | [L51 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/%2523Pixtt_Uxnikk.lua#L51) Pixtt, Uxnikk, someone, better, shouts, begin, gets · question • [L52 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/%2523Pixtt_Uxnikk.lua#L52) Pixtt, Kekken, possibly, shouts, can't, worse |
| event\_timer · 53 | rand == 9 | [L54 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/%2523Pixtt_Uxnikk.lua#L54) Pixxt, Uxnikk, Bah, fighting, incensed, straight, scowls, call · question • [L55 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/%2523Pixtt_Uxnikk.lua#L55) Pixtt, Kekken, minutes, effort, little, shouts, exert |
| event\_timer · 56 | rand == 10 | [L57 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/%2523Pixtt_Uxnikk.lua#L57) Pixtt, Uxnikk, Hit, shouts • [L58 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/%2523Pixtt_Uxnikk.lua#L58) Pixtt, Kekken, shouts, down, he's |
| event\_timer · 59 | rand == 11 | [L60 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/%2523Pixtt_Uxnikk.lua#L60) Pixxt, Uxnikk, Pathetic, laughter, breaks • [L61 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/%2523Pixtt_Uxnikk.lua#L61) Pixtt, Kekken, Let's, shouts, fight, real |
| event\_timer · 62 | rand == 12 | [L63 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/%2523Pixtt_Uxnikk.lua#L63) Pixxt, Uxnikk, Bah, exaggerated, exciting, happens, feigns, wake • [L64 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/%2523Pixtt_Uxnikk.lua#L64) Pixtt, Kekken, exciting, happen, shouts · question |
| event\_timer · 65 | rand == 13 | [L66 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/%2523Pixtt_Uxnikk.lua#L66) Pixtt, Uxnikk, shouts, slugs, last · question • [L67 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/%2523Pixtt_Uxnikk.lua#L67) Pixtt, Kekken, They're, sweating, already, shouts |
| event\_timer · 68 | rand == 14 | [L69 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/%2523Pixtt_Uxnikk.lua#L69) Pixtt, Uxnikk, Looks, promotion, passed, shouts • [L70 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/%2523Pixtt_Uxnikk.lua#L70) Pixtt, Kekken, unappreciated, shouts, work · question |
| event\_timer · 71 | rand == 15 | [L72 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/%2523Pixtt_Uxnikk.lua#L72) Pixxt, Uxnikk, Pfah, mockingly, screams, mercy · conflict • [L73 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/%2523Pixtt_Uxnikk.lua#L73) Pixtt, Kekken, indeed, mercy', shouts |
| event\_timer · 74 | rand == 16 | [L75 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/%2523Pixtt_Uxnikk.lua#L75) Pixtt, Uxnikk, Remember, animal, shouts, shreds, slave, tore · question • [L76 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/%2523Pixtt_Uxnikk.lua#L76) Pixtt, Kekken, forget, shouts · question |
| event\_timer · 77 | rand == 17 | [L78 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/%2523Pixtt_Uxnikk.lua#L78) Pixtt, Uxnikk, disgust, thought, battle, spits, real · question • [L79 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/%2523Pixtt_Uxnikk.lua#L79) Pixtt, Kekken, Looks, expectations, weren't, shouts, quite |
| event\_timer · 80 | rand == 18 | [L81 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/%2523Pixtt_Uxnikk.lua#L81) Pixtt, Uxnikk, almost, rubble, arena, chunk, toss · question • [L82 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/%2523Pixtt_Uxnikk.lua#L82) Pixtt, Kekken, shouts, nice, toss |
| event\_timer · 83 | rand == 19 | [L84 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/%2523Pixtt_Uxnikk.lua#L84) Pixtt, Uxnikk, Officiator, Hmph, unacceptable, downtime, between, matches, delays · question • [L85 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/%2523Pixtt_Uxnikk.lua#L85) Pixtt, Kekken, principle, amounts, paltry, shouts, coins |
| event\_timer · 86 | rand == 20 | [L87 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/%2523Pixtt_Uxnikk.lua#L87) Pixtt, Uxnikk, three-legged, everything, scrawny, corner, shouts · hunt • [L88 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/%2523Pixtt_Uxnikk.lua#L88) Pixtt, Kekken, Hmph, shouts |

## I06000

**player** · shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/player.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_player\_pickup · 2 | e.item.ID == 52154 | signal keymaster · 282116, 1 |

## I05973

**Qiz** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/%2523Qiz.lua)

NPC candidates 282074

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | set\_timer "check", 5 \* 1000 |
| event\_combat · 4 | otherwise | stop\_timer "check" |
| callback 13 · 10>14 | e.timer == "check" → ent:IsClient() and ent.X \< -402 or ent.X \> 70 or ent.Y \> 645 or ent.Y \< 475 | [L16 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/%2523Qiz.lua#L16) slaughtered, officiator, allowing, courtesy, observe • MovePC 282, -168, 330, 4.3, 0 • CastSpell 3230, NPC.ID |

## I05974

**Ranguali** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/%2523Ranguali.lua)

NPC candidates 282048

**Inputs** · hail / taskmistress krisz / reward

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/%2523Ranguali.lua#L3) \[Taskmistress Krisz\] · Another, Hmph, Taskmistress, Krisz, Legion, Mata, Muram, adventurer, coliseum, against, destroy, looking · hunt, conflict, question |
| event\_say · 4 | e.message:findi("taskmistress krisz") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/%2523Ranguali.lua#L5) \[rewards\] · She's, Krisz, Taskmistress, imagination, continues, dangerous, imbeciles, magnitude · question |
| event\_say · 6>7 | e.message:findi("reward") → player:HasItem(52133) | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/%2523Ranguali.lua#L8) Taskmistress's, Unfortunately, Pristine, Ixt, Fur, advantage, continues, recovered, grooming, together |
| event\_say · 6>9 | e.message:findi("reward") → player:HasItem(52119) | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/%2523Ranguali.lua#L10) Taskmistress, Krisz, There's, handsomely, enemies, exactly, herself, someone · gratitude |
| event\_say · 6>11 | e.message:findi("reward") → player:HasItem(52116) | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/%2523Ranguali.lua#L12) Incredible, Equifinis, legendary, missing, reforge, called, easily · variable |
| event\_say · 6>13 | e.message:findi("reward") → player:HasItem(52118) | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/%2523Ranguali.lua#L14) Krisz, Even, Hmm, Assuming, obviously, sculpting, located, magical, require · question · variable |
| event\_say · 6>15 | e.message:findi("reward") → otherwise | [L16 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/%2523Ranguali.lua#L16) Krisz, Otherwise, quizzically, realize, killed, you've, looks · hunt, question |

## I05975

**Taskmistress Krisz** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/%2523Taskmistress_Krisz.lua)

NPC candidates 282105

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | [L2 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/%2523Taskmistress_Krisz.lua#L2) Taskmistress, Krisz, Kekken, Uxnikk, shouts, fools · question |
| event\_spawn · - | — | set\_next\_hp\_event 40 |
| event\_spawn · - | — | set\_timer "depop", 1200 \* 1000 |
| event\_hp · 11 | e.hp\_event == 40 | set\_next\_hp\_event 30 |
| event\_hp · 15 | e.hp\_event == 30 | set\_next\_hp\_event 20 |
| event\_hp · 19 | e.hp\_event == 20 | set\_next\_hp\_event 10 |
| event\_hp · 23 | e.hp\_event == 10 | set\_next\_hp\_event 5 |
| event\_hp · 30 | e.inc\_hp\_event == 42 | set\_next\_hp\_event 40 |
| event\_timer · 38 | e.timer == "depop" | stop\_timer "depop" • depop |
| event\_combat · 49>51 | otherwise → NPC.HPRatio \< 40 | set\_next\_inc\_hp\_event 42 |
| event\_combat · 49>53 | otherwise → NPC.HPRatio \> 40 | set\_next\_hp\_event 40 |
| event\_death\_complete · - | — | depop\_with\_timer 282115 |

## I05976

**Turlini** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/%2523Turlini.lua)

Empty file. No dialogue inferred.

## I05977

**Viqu the Blindeye** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/%2523Viqu_the_Blindeye.lua)

NPC candidates 282106

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_next\_hp\_event 45 |
| event\_hp · 7 | e.hp\_event == 45 | set\_timer "casting", 20 \* 1000 • set\_next\_inc\_hp\_event 45 |
| event\_hp · 10 | e.inc\_hp\_event == 45 | stop\_timer "casting" • set\_next\_hp\_event 45 |
| event\_timer · 17>19 | e.timer == "casting" → roll \>= 50 | [L20 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/%2523Viqu_the_Blindeye.lua#L20) releases, arrows, volley • set\_timer "casting", 20 \* 1000 |
| event\_timer · 17>19>22 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 1 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |
| event\_timer · 17>19>24 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 2 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |
| event\_timer · 17>19>27 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 3 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |
| event\_timer · 17>19>31 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 4 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |
| event\_timer · 17>19>36 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 5 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |
| event\_timer · 17>19>42 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 6 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |

## I05978

**Xnoz** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/%2523Xnoz.lua)

NPC candidates 282082

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | set\_timer "check", 5 \* 1000 |
| event\_combat · 4 | otherwise | stop\_timer "check" |
| callback 13 · 10>14 | e.timer == "check" → ent:IsClient() and ent.X \< -402 or ent.X \> 70 or ent.Y \> 645 or ent.Y \< 475 | [L16 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riwwi/%2523Xnoz.lua#L16) slaughtered, officiator, allowing, courtesy, observe • MovePC 282, -168, 330, 4.3, 0 • CastSpell 3230, NPC.ID |

