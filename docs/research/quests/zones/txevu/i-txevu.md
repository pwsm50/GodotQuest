# txevu · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[](#i07502) · [a jailer](#i07503) · [a jailer](#i07504) · [a kyv hunter](#i07511) · [a mastruq battlebrute](#i07512) · [a mastruq battlebrute](#i07513) · [a mastruq chaosslayer](#i07514) · [a noc bloodluster](#i07515) · [a vengeful apparition](#i07505) · [a vengeful apparition](#i07506) · [an aneuk nervehammer](#i07516) · [an enslaved destroyer](#i07517) · [an enthralled deathbringer](#i07518) · [an ikaav binder](#i07519) · [an ikaav binder](#i07520) · [an ikaav detainer](#i07521) · [an ikaav ruiner](#i07522) · [an ukun deathfang](#i07523) · [Aneuk Nyrt Ymosa](#i07491) · [Aneuk Rilst Uskst](#i07492) · [arena](#i07524) · [Hamari Nedu](#i07507) · [Ikaav Nysf Lleiv](#i07493) · [Ikaav Ritualist](#i07508) · [Inquisitor Chiak Tansk](#i07494) · [Inquisitor Lliev Kinth](#i07495) · [Ixt Kial Ivesi](#i07496) · [Ixt Quall Nalnn](#i07497) · [player](#i07525) · [script init](#i07526) · [The sound](#i07509) · [Tiv Prayer Chanter](#i07510) · [Vrex Stonemaster Hateq](#i07498) · [Vrex Stonemaster Lorasa](#i07499) · [Vrex Stonemaster Veset](#i07500) · [Zun-Muram Tkarish Zyk](#i07501)

## I07502

**** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/txevu/297039.lua)

NPC candidates 297039

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 3 | e.joined | depop\_with\_timer |

## I07503

**a jailer** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/txevu/297075.lua)

NPC candidates 297075

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "emoteone", 10 \* 1000 |
| event\_timer · 25 | e.timer == "emoteone" | stop\_timer "emoteone" • set\_timer "emotetwo", 5 \* 1000 |
| event\_timer · 29 | e.timer == "emotetwo" | stop\_timer "emotetwo" • set\_timer "emotethree", 5 \* 1000 |
| event\_timer · 33 | e.timer == "emotethree" | stop\_timer "emotethree" |
| event\_timer · 33>35 | e.timer == "emotethree" → ProximityCheck(1454, -213, -328, 80) | spawn2 a\_vengeful\_apparition · 297152, 0, 0, 1500, -180, -328, 396 • spawn2 a\_vengeful\_apparition · 297152, 0, 0, 1500, -234, -328, 460 • spawn2 a\_vengeful\_apparition · 297152, 0, 0, 1469, -236, -328, 510 • spawn2 a\_vengeful\_apparition · 297152, 0, 0, 1449, -235, -328, 510 • spawn2 a\_vengeful\_apparition · 297152, 0, 0, 1413, -234, -328, 72 • spawn2 a\_vengeful\_apparition · 297152, 0, 0, 1412, -207, -328, 134 • set\_timer "check", 60 \* 1000 |
| event\_timer · 33>44 | e.timer == "emotethree" → otherwise | depop |
| event\_timer · 47>48 | e.timer == "check" → not ProximityCheck(1454, -213, -328, 80) | depop\_all 297152 • depop |

## I07504

**a jailer** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/txevu/297076.lua)

NPC candidates 297076

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "emoteone", 10 \* 1000 |
| event\_timer · 25 | e.timer == "emoteone" | stop\_timer "emoteone" • set\_timer "emotetwo", 5 \* 1000 |
| event\_timer · 29 | e.timer == "emotetwo" | stop\_timer "emotetwo" • set\_timer "emotethree", 5 \* 1000 |
| event\_timer · 33 | e.timer == "emotethree" | stop\_timer "emotethree" |
| event\_timer · 33>35 | e.timer == "emotethree" → ProximityCheck(1454, 213, -328, 80) | spawn2 a\_vengeful\_apparition · 297077, 0, 0, 1500, 180, -328, 396 • spawn2 a\_vengeful\_apparition · 297077, 0, 0, 1500, 234, -328, 308 • spawn2 a\_vengeful\_apparition · 297077, 0, 0, 1469, 236, -328, 260 • spawn2 a\_vengeful\_apparition · 297077, 0, 0, 1449, 235, -328, 236 • spawn2 a\_vengeful\_apparition · 297077, 0, 0, 1413, 234, -328, 200 • spawn2 a\_vengeful\_apparition · 297077, 0, 0, 1412, 207, -328, 138 • set\_timer "check", 60 \* 1000 |
| event\_timer · 33>44 | e.timer == "emotethree" → otherwise | depop |
| event\_timer · 47>48 | e.timer == "check" → not ProximityCheck(1454, 213, -328, 80) | depop\_all 297077 • depop |

## I07511

**a kyv hunter** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/txevu/a_kyv_hunter.lua)

NPC candidates 297017, 297019, 297007, 297130, 297045, 297000, 297016, 297031, 297004, 297120

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_next\_hp\_event 45 |
| event\_hp · 7 | e.hp\_event == 45 | set\_timer "casting", 20 \* 1000 • set\_next\_inc\_hp\_event 45 |
| event\_hp · 10 | e.inc\_hp\_event == 45 | stop\_timer "casting" • set\_next\_hp\_event 45 |
| event\_timer · 17>19 | e.timer == "casting" → roll \>= 50 | [L20 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/txevu/a_kyv_hunter.lua#L20) releases, arrows, volley • set\_timer "casting", 20 \* 1000 |
| event\_timer · 17>19>22 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 1 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |
| event\_timer · 17>19>24 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 2 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |
| event\_timer · 17>19>27 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 3 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |
| event\_timer · 17>19>31 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 4 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |
| event\_timer · 17>19>36 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 5 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |
| event\_timer · 17>19>42 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 6 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |

## I07512

**a mastruq battlebrute** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/txevu/a_mastruq_battlebrute.lua)

NPC candidates 297024, 297020, 297029, 297022, 297018

See the source for control flow or shared behavior.

## I07513

**a mastruq battlebrute** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/txevu/a_mastruq_battlebrute_.lua)

NPC candidates 297024, 297020, 297029, 297022, 297018

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 4 | e.joined | set\_timer "OOBcheck", 3000 |
| event\_combat · 6 | otherwise | stop\_timer "OOBcheck" |
| event\_timer · 12 | e.timer=="OOBcheck" | stop\_timer "OOBcheck" |
| event\_timer · 12>14 | e.timer=="OOBcheck" → NPC.X \< 1215 or NPC.Y \> 106 or NPC.Y \< -106 | CastSpell 3791, NPC.ID |
| event\_timer · 12>18 | e.timer=="OOBcheck" → otherwise | set\_timer "OOBcheck", 3 \* 1000 |

## I07514

**a mastruq chaosslayer** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/txevu/a_mastruq_chaosslayer.lua)

NPC candidates 297159

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 4 | e.joined | set\_timer "OOBcheck", 3000 |
| event\_combat · 6 | otherwise | stop\_timer "OOBcheck" |
| event\_timer · 12 | e.timer=="OOBcheck" | stop\_timer "OOBcheck" |
| event\_timer · 12>14 | e.timer=="OOBcheck" → NPC.X \< 1215 or NPC.Y \> 106 or NPC.Y \< -106 | CastSpell 3791, NPC.ID |
| event\_timer · 12>18 | e.timer=="OOBcheck" → otherwise | set\_timer "OOBcheck", 3 \* 1000 |

## I07515

**a noc bloodluster** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/txevu/a_noc_bloodluster.lua)

NPC candidates 297079, 297015, 297122, 297078

See the source for control flow or shared behavior.

## I07505

**a vengeful apparition** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/txevu/297077.lua)

NPC candidates 297077

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 3 | e.joined | set\_timer "OOBcheck", 3000 |
| event\_combat · 5 | otherwise | stop\_timer "OOBcheck" |
| event\_timer · 11 | e.timer=="OOBcheck" | stop\_timer "OOBcheck" |
| event\_timer · 11>13 | e.timer=="OOBcheck" → NPC.Y \< 175 | CastSpell 3791, NPC.ID |
| event\_timer · 11>17 | e.timer=="OOBcheck" → otherwise | set\_timer "OOBcheck", 3 \* 1000 |

## I07506

**a vengeful apparition** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/txevu/297152.lua)

NPC candidates 297152

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 3 | e.joined | set\_timer "OOBcheck", 3000 |
| event\_combat · 5 | otherwise | stop\_timer "OOBcheck" |
| event\_timer · 11 | e.timer=="OOBcheck" | stop\_timer "OOBcheck" |
| event\_timer · 11>13 | e.timer=="OOBcheck" → NPC.Y \> -175 | CastSpell 3791, NPC.ID |
| event\_timer · 11>17 | e.timer=="OOBcheck" → otherwise | set\_timer "OOBcheck", 3 \* 1000 |

## I07516

**an aneuk nervehammer** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/txevu/an_aneuk_nervehammer.lua)

NPC candidates 297161

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 5 | e.joined | set\_timer "OOBcheck", 3000 |
| event\_combat · 7 | otherwise | stop\_timer "OOBcheck" |
| event\_timer · 13 | e.timer=="OOBcheck" | stop\_timer "OOBcheck" |
| event\_timer · 13>15 | e.timer=="OOBcheck" → NPC.X \< 1215 or NPC.Y \> 106 or NPC.Y \< -106 | CastSpell 3791, NPC.ID |
| event\_timer · 13>19 | e.timer=="OOBcheck" → otherwise | set\_timer "OOBcheck", 3 \* 1000 |

## I07517

**an enslaved destroyer** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/txevu/an_enslaved_destroyer.lua)

NPC candidates 297118, 297114, 297112, 297113, 297116

See the source for control flow or shared behavior.

## I07518

**an enthralled deathbringer** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/txevu/an_enthralled_deathbringer.lua)

NPC candidates 297115, 297117, 297111, 297126, 297119

See the source for control flow or shared behavior.

## I07519

**an ikaav binder** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/txevu/an_ikaav_binder.lua)

NPC candidates 297030, 297013, 297128, 297028, 297121

See the source for control flow or shared behavior.

## I07520

**an ikaav binder** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/txevu/an_ikaav_binder_.lua)

NPC candidates 297030, 297013, 297128, 297028, 297121

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 5 | e.joined | set\_timer "OOBcheck", 3000 |
| event\_combat · 7 | otherwise | stop\_timer "OOBcheck" |
| event\_timer · 13 | e.timer=="OOBcheck" | stop\_timer "OOBcheck" |
| event\_timer · 13>15 | e.timer=="OOBcheck" → NPC.X \< 1215 or NPC.Y \> 106 or NPC.Y \< -106 | CastSpell 3791, NPC.ID |
| event\_timer · 13>19 | e.timer=="OOBcheck" → otherwise | set\_timer "OOBcheck", 3 \* 1000 |

## I07521

**an ikaav detainer** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/txevu/an_ikaav_detainer.lua)

NPC candidates 297138, 297135, 297202, 297139, 297169

See the source for control flow or shared behavior.

## I07522

**an ikaav ruiner** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/txevu/an_ikaav_ruiner.lua)

NPC candidates 297009, 297021, 297010, 297014, 297008

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death · - | — | CastSpell 1387, NPC.ID |

## I07523

**an ukun deathfang** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/txevu/an_ukun_deathfang.lua)

NPC candidates 297047, 297046, 297187, 297151

See the source for control flow or shared behavior.

## I07491

**Aneuk Nyrt Ymosa** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/txevu/%2523Aneuk_Nyrt_Ymosa.lua)

NPC candidates 297025

**Inputs** · e.self:GetY()

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | box box 118.5, 19.5, 138.5, 288.5 |
| event\_spawn · - | — | set\_timer "tether", 6000 |
| event\_timer · 10 | not tether\_box:contains(NPC.X, NPC.Y) | SetHP NPC.MaxHP • CastSpell 3791, NPC.ID |

## I07492

**Aneuk Rilst Uskst** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/txevu/%2523Aneuk_Rilst_Uskst.lua)

NPC candidates 297023

**Inputs** · e.self:GetY()

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | box box -19.5, -118.5, 138.5, 288.5 |
| event\_spawn · - | — | set\_timer "tether", 6000 |
| event\_timer · 10 | not tether\_box:contains(NPC.X, NPC.Y) | SetHP NPC.MaxHP • CastSpell 3791, NPC.ID |

## I07524

**arena** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/txevu/arena.lua)

NPC candidates 297041

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "spawncondition", 60 \* 60 \* 1000 |
| event\_timer · - | — | stop\_timer "spawncondition" |
| event\_timer · - | — | spawn\_condition "txevu", 0, 6, 1 |
| event\_timer · - | — | depop 297034 |

## I07507

**Hamari Nedu** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/txevu/Hamari_Nedu.lua)

NPC candidates 297092

**Inputs** · hail / help / Tkarish / constructs / signet of command / open the way

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | [L1 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/txevu/Hamari_Nedu.lua#L1) Tacvi, Seat, Slaver |
| file · - | — | [L3 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/txevu/Hamari_Nedu.lua#L3) Tacvi, Seat, Slaver |
| event\_say · 11>12 | e.message:findi("hail") → player:HasItem(64034) | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/txevu/Hamari_Nedu.lua#L13) \[open the way\] · Signet, Command, Tunat, Muram, tunat'muram, prepared, reaches, temple, power · variable • [L13 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/txevu/Hamari_Nedu.lua#L13) open |
| event\_say · 11>14 | e.message:findi("hail") → otherwise | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/txevu/Hamari_Nedu.lua#L16) \[help\] · Aaaaahh, Trushar, Muramites, information, frightened, monsters, someone, waiting · gratitude · variable • [L16 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/txevu/Hamari_Nedu.lua#L16) See source |
| event\_say · 18 | e.message:findi("help") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/txevu/Hamari_Nedu.lua#L19) \[Tkarish\] · Tkarish, two-headed, prisoners, pleasant, wouldn't, awaited · variable • [L19 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/txevu/Hamari_Nedu.lua#L19) Tkarish |
| event\_say · 20 | e.message:findi("Tkarish") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/txevu/Hamari_Nedu.lua#L21) \[constructs\] · Zun, Muram, Tkarish, Zyk, Fortunately, Unfortunately, constructs, zun'muram, arrogant, demanded, servants · standing · variable • [L21 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/txevu/Hamari_Nedu.lua#L21) constructs |
| event\_say · 22 | e.message:findi("constructs") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/txevu/Hamari_Nedu.lua#L23) \[Signet of Command\] · Muramites, Tkarish, Tunat, Muram, Signet, Command, tunat'muram, constructs, commander, overheard, reachable · standing · variable • [L23 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/txevu/Hamari_Nedu.lua#L23) Signet, Command |
| event\_say · 24 | e.message:findi("signet of command") | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/txevu/Hamari_Nedu.lua#L25) Tkarish's, Signet, Command, Tkarish, constructs, construct, influence, activate, convince |
| event\_say · 26>29>30 | e.message:findi("open the way") → player:HasItem(64034) → not is\_gm and player.RaidMemberCountInZone \< 18 | [L31 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/txevu/Hamari_Nedu.lua#L31) Hamari, Nedu, dangerous, comrades, eighteen, perilous, friends · directions |
| event\_say · 26>29>32 | e.message:findi("open the way") → player:HasItem(64034) → not is\_gm and player:DoesAnyPartyMemberHaveLockout(tacvi, "Replay Timer", 54) | [L33 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/txevu/Hamari_Nedu.lua#L33) Hamari, Nedu, expedition, recently, someone, afraid, allow |
| event\_say · 26>29>34 | e.message:findi("open the way") → player:HasItem(64034) → otherwise | [L35 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/txevu/Hamari_Nedu.lua#L35) Hamari, Nedu, Place, encounter, revealed, vicious, altars, behind · request |

## I07493

**Ikaav Nysf Lleiv** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/txevu/%2523Ikaav_Nysf_Lleiv.lua)

NPC candidates 297090

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | spawn\_condition "txevu", 0, 4, 1 |
| event\_spawn · - | — | set\_next\_hp\_event 75 |
| event\_combat · 11 | e.joined | set\_timer "spawn\_golem", add\_timer • stop\_timer "reset" |
| event\_combat · 15 | otherwise | SetHP NPC.MaxHP • set\_next\_hp\_event 75 • set\_timer "reset", 20 \* 60 \* 1000 |
| event\_timer · 26>32>34 | e.timer == "spawn\_golem" → stonemasters \> 0 → math.random(4) \< 4 | spawn2 Onyx\_Sentinel · 297221, 0, 0, 943, 0, -368, 384 |
| event\_timer · 26>32>36 | e.timer == "spawn\_golem" → stonemasters \> 0 → otherwise | spawn2 Onyx\_Rockchanter · 297219, 0, 0, 943, 0, -368, 384 |
| event\_timer · 26>32 | e.timer == "spawn\_golem" → stonemasters \> 0 | set\_timer "spawn\_golem", add\_timer |
| event\_timer · 26>43 | e.timer == "spawn\_golem" → otherwise | stop\_timer "spawn\_golem" |
| event\_timer · 47 | e.timer == "malicious\_intent" | CastSpell 1237, NPC.ID • set\_timer "malicious\_intent", 90000 |
| event\_timer · 51 | e.timer == "curse\_of\_flames" | CastSpell 1238, NPC.ID • set\_timer "curse\_of\_flames", 60000 |
| event\_timer · 54 | e.timer == "reset" | stop\_timer "reset" • signal 51573, 2 • signal 51572, 2 • signal 51574, 2 • depop\_all 297221 • depop\_all 297219 |
| event\_hp · 84>86 | e.hp\_event == 75 → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(297089) | [L87 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/txevu/%2523Ikaav_Nysf_Lleiv.lua#L87) Ikaav, Nysf, Lliev, intensifying, stonemasters, shielding, energies, falters • signal #Vrex\_Stonemaster\_Hateq · 297089, 1 • set\_next\_hp\_event 50 |
| event\_hp · 91 | e.hp\_event == 50 | set\_timer "malicious\_intent", 20000 |
| event\_hp · 91>93 | e.hp\_event == 50 → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(297088) | [L94 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/txevu/%2523Ikaav_Nysf_Lleiv.lua#L94) Ikaav, Nysf, Lliev, intensifying, stonemasters, shielding, energies, falters • signal #Vrex\_Stonemaster\_Lorasa · 297088, 1 • set\_next\_hp\_event 25 |
| event\_hp · 98 | e.hp\_event == 25 | set\_timer "curse\_of\_flames", 10000 |
| event\_hp · 98>100 | e.hp\_event == 25 → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(297087) | [L101 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/txevu/%2523Ikaav_Nysf_Lleiv.lua#L101) Ikaav, Nysf, Lliev, intensifying, stonemaster, shielding, energies, falters • signal #Vrex\_Stonemaster\_Veset · 297087, 1 |
| event\_death\_complete · - | — | spawn\_condition "txevu", 0, 4, 0 |

## I07508

**Ikaav Ritualist** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/txevu/Ikaav_Ritualist.lua)

NPC candidates 297147

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · - | — | set\_timer 'wipe\_aggro', 5 \* 1000 |
| event\_timer · 8 | e.timer == 'wipe\_aggro' | stop\_timer e.timer |
| event\_timer · 11>14 | e.timer == "aggrolink" → npc.valid and not npc:IsEngaged() and (npc.NPCTypeID == 297148 or npc.NPCTypeID == 297149 or npc.NPCTypeID == 297147 or npc.NPCTypeID == 297150) | AddToHateList NPC.HateRandom, 1 |
| event\_death\_complete · - | — | signal #Zun\`Muram\_Tkarish\_Zyk · 297150, 297147 |
| event\_combat · 27 | e.joined | set\_timer "aggrolink", 3 \* 1000 |
| event\_combat · 29 | otherwise | stop\_timer "aggrolink" |

## I07494

**Inquisitor Chiak Tansk** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/txevu/%2523Inquisitor_Chiak_Tansk.lua)

NPC candidates 297148

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 4 | e.joined | set\_timer "OOBcheck", 3000 • set\_timer "aggrolink", 3 \* 1000 |
| event\_combat · 7 | otherwise | stop\_timer "OOBcheck" • stop\_timer "aggrolink" |
| event\_timer · 14 | e.timer=="OOBcheck" | stop\_timer "OOBcheck" |
| event\_timer · 14>16 | e.timer=="OOBcheck" → NPC.X \< 1215 or NPC.Y \> 106 or NPC.Y \< -106 | CastSpell 3791, NPC.ID |
| event\_timer · 14>20 | e.timer=="OOBcheck" → otherwise | set\_timer "OOBcheck", 3 \* 1000 |
| event\_timer · 23>26 | e.timer == "aggrolink" → npc.valid and not npc:IsEngaged() and (npc.NPCTypeID == 297148 or npc.NPCTypeID == 297149 or npc.NPCTypeID == 297147 or npc.NPCTypeID == 297150) | AddToHateList NPC.HateRandom, 1 |

## I07495

**Inquisitor Lliev Kinth** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/txevu/%2523Inquisitor_Lliev_Kinth.lua)

NPC candidates 297149

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 4 | e.joined | set\_timer "OOBcheck", 3000 • set\_timer "aggrolink", 3 \* 1000 |
| event\_combat · 7 | otherwise | stop\_timer "OOBcheck" • stop\_timer "aggrolink" |
| event\_timer · 14 | e.timer=="OOBcheck" | stop\_timer "OOBcheck" |
| event\_timer · 14>16 | e.timer=="OOBcheck" → NPC.X \< 1215 or NPC.Y \> 106 or NPC.Y \< -106 | CastSpell 3791, NPC.ID |
| event\_timer · 14>20 | e.timer=="OOBcheck" → otherwise | set\_timer "OOBcheck", 3 \* 1000 |
| event\_timer · 23>26 | e.timer == "aggrolink" → npc.valid and not npc:IsEngaged() and (npc.NPCTypeID == 297148 or npc.NPCTypeID == 297149 or npc.NPCTypeID == 297147 or npc.NPCTypeID == 297150) | AddToHateList NPC.HateRandom, 1 |

## I07496

**Ixt Kial Ivesi** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/txevu/%2523Ixt_Kial_Ivesi.lua)

NPC candidates 297044, 297043, 297091

**Inputs** · e.self:GetY()

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | box box -15.5, -160.5, 751.5, 832.5 |
| event\_spawn · - | — | set\_timer "tether", 6000 |
| event\_timer · 10 | not tether\_box:contains(NPC.X, NPC.Y) | SetHP NPC.MaxHP • CastSpell 3791, NPC.ID |

## I07497

**Ixt Quall Nalnn** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/txevu/%2523Ixt_Quall_Nalnn.lua)

NPC candidates 297049, 297074, 297032

**Inputs** · e.self:GetY()

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | box box 160.5, 15.5, 751.5, 832.5 |
| event\_spawn · - | — | set\_timer "tether", 6000 |
| event\_timer · 10 | not tether\_box:contains(NPC.X, NPC.Y) | SetHP NPC.MaxHP • CastSpell 3791, NPC.ID |

## I07525

**player** · dialogue, shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/txevu/player.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | [L1 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/txevu/player.lua#L1) Tacvi, Seat, Slaver |
| file · - | — | [L3 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/txevu/player.lua#L3) Tacvi, Seat, Slaver |
| event\_click\_door · 15>16 | door\_id == 55 → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(297082) | signal #Ukun\_Bloodfeaster · 297082, 1 |
| event\_click\_door · 19>20>21>22 | door\_id == 23 → NPC.Inventory:HasItem(64034, 1, 32) == Slot.Cursor → not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(297150) → not is\_gm and NPC.RaidMemberCountInZone \< 18 | [L23 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/txevu/player.lua#L23) dangerous, comrades, eighteen, perilous, friends · directions |
| event\_click\_door · 19>20>21>24 | door\_id == 23 → NPC.Inventory:HasItem(64034, 1, 32) == Slot.Cursor → not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(297150) → not is\_gm and NPC:DoesAnyPartyMemberHaveLockout(tacvi, "Replay Timer", 54) | [L25 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/txevu/player.lua#L25) Someone, expedition, recently, party |
| event\_click\_door · 19>30>34 | door\_id == 23 → otherwise → otherwise | [L35 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/txevu/player.lua#L35) adventure, gateway, needed, sealed, slaver |
| event\_click\_door · 38>42 | door\_id == 25 → otherwise | [L43 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/txevu/player.lua#L43) adventure, gateway, needed, sealed, slaver |
| event\_enter\_zone · 55 | NPC.BindZoneID == 297 | [L56 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/txevu/player.lua#L56) Illegal, Bind • MovePC 69, 840, 70, 0, 0 |

## I07526

**script init** · shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/txevu/script_init.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | load\_encounter "acm" |
| file · - | — | load\_encounter 'champ' |
| file · - | — | load\_encounter 'bloodfeaster' |
| file · - | — | load\_encounter "highpriest" |

## I07509

**The sound** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/txevu/The_sound.lua)

NPC candidates 297224

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/txevu/The_sound.lua#L3) hallways, battle, echoes, ahead, down • depop\_with\_timer |

## I07510

**Tiv Prayer Chanter** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/txevu/Tiv_Prayer_Chanter.lua)

NPC candidates 297065, 297067, 297066, 297063, 297068, 297064, 297062, 297070, 297071, 297069

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "dostuff", 5 \* 1000 |
| event\_spawn · - | — | set\_timer "dostufftwo", 10 \* 1000 |
| event\_timer · 7 | e.timer == "dostuff" | stop\_timer "dostuff" |
| event\_timer · 13 | e.timer == "dostufftwo" | stop\_timer "dostufftwo" |

## I07498

**Vrex Stonemaster Hateq** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/txevu/%2523Vrex_Stonemaster_Hateq.lua)

NPC candidates 297089

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | [L29 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/txevu/%2523Vrex_Stonemaster_Hateq.lua#L29) Vrex, Stonemasters, attempt, comrade, breath, fallen, leaves |

## I07499

**Vrex Stonemaster Lorasa** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/txevu/%2523Vrex_Stonemaster_Lorasa.lua)

NPC candidates 297088

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | [L29 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/txevu/%2523Vrex_Stonemaster_Lorasa.lua#L29) Vrex, Stonemaster, continuing, chanting, renewed, falter, moment |

## I07500

**Vrex Stonemaster Veset** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/txevu/%2523Vrex_Stonemaster_Veset.lua)

NPC candidates 297087

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | [L29 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/txevu/%2523Vrex_Stonemaster_Veset.lua#L29) Vrex, Stonemaster, chanting, finally, death, final, stops · conflict |

## I07501

**Zun-Muram Tkarish Zyk** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/txevu/%2523Zun-Muram_Tkarish_Zyk.lua)

NPC candidates 297150

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | spawn\_event spawn\_event |
| event\_combat · 13 | e.joined | set\_timer "banishHateTop", eq.ChooseRandom(30,120) \* 1000 • set\_timer "spawn\_add", add\_timer • set\_timer "wanton", 15000 • set\_timer "OOBcheck", 3000 • stop\_timer "fail\_check" • set\_timer "aggrolink", 3 \* 1000 |
| event\_combat · 21 | otherwise | stop\_timer "banishHateTop" • stop\_timer "spawn\_add" • stop\_timer "wanton" • signal Ikaav\_Ritualist · 297147, 297150 • stop\_timer "OOBcheck" • set\_timer "fail\_check", 20 \* 60 \* 1000 • stop\_timer "aggrolink" |
| event\_timer · 35>36>37 | e.timer == "ghost\_check" → banished\_pc ~= nil → banished\_pc.X \>= 1410 and banished\_pc.X \<= 1501 and banished\_pc.Y \>= 178 and banished\_pc.Y \<= 237 | [L39 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/txevu/%2523Zun-Muram_Tkarish_Zyk.lua#L39) Angered, apparitions, chilling, presence, nearby, throat • spawn2 a\_vengeful\_apparition · 297152, 0, 0, 1500, 180, -328, 396 • spawn2 a\_vengeful\_apparition · 297152, 0, 0, 1500, 234, -328, 308 • spawn2 a\_vengeful\_apparition · 297152, 0, 0, 1469, 236, -328, 260 • spawn2 a\_vengeful\_apparition · 297152, 0, 0, 1449, 235, -328, 236 • spawn2 a\_vengeful\_apparition · 297152, 0, 0, 1413, 234, -328, 200 • spawn2 a\_vengeful\_apparition · 297152, 0, 0, 1412, 207, -328, 138 |
| event\_timer · 35>36>46 | e.timer == "ghost\_check" → banished\_pc ~= nil → banished\_pc.X \>= 1410 and banished\_pc.X \<= 1501 and banished\_pc.Y \>= -237 and banished\_pc.Y \<= -178 | [L48 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/txevu/%2523Zun-Muram_Tkarish_Zyk.lua#L48) Angered, apparitions, chilling, presence, nearby, throat • spawn2 a\_vengeful\_apparition · 297152, 0, 0, 1500, -180, -328, 396 • spawn2 a\_vengeful\_apparition · 297152, 0, 0, 1500, -234, -328, 460 • spawn2 a\_vengeful\_apparition · 297152, 0, 0, 1469, -236, -328, 510 • spawn2 a\_vengeful\_apparition · 297152, 0, 0, 1449, -235, -328, 510 • spawn2 a\_vengeful\_apparition · 297152, 0, 0, 1413, -234, -328, 72 • spawn2 a\_vengeful\_apparition · 297152, 0, 0, 1412, -207, -328, 134 |
| event\_timer · 35 | e.timer == "ghost\_check" | stop\_timer "ghost\_check" |
| event\_timer · 58>60 | e.timer == "banishHateTop" → banished\_pc ~= nil | [L61 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/txevu/%2523Zun-Muram_Tkarish_Zyk.lua#L61) Zun, Muram, Tkarish, Zyk, Rot, insolence, tells, tired, grow, home |
| event\_timer · 58>60>64>66>68 | e.timer == "banishHateTop" → banished\_pc ~= nil → banished\_pc:IsClient() → banished\_pc\_v.valid → rand == 1 | MovePC 297, 1475, 205, -327, 255 • spawn2 a\_jailer · 297076, 0, 0, 1475, 205, -327, 0 |
| event\_timer · 58>60>64>66>72 | e.timer == "banishHateTop" → banished\_pc ~= nil → banished\_pc:IsClient() → banished\_pc\_v.valid → rand == 2 | MovePC 297, 1475, -205, -327, 0 • spawn2 a\_jailer · 297075, 0, 0, 1475, -205, -327, 0 |
| event\_timer · 83>84>88 | e.timer == "spawn\_add" → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(297147) → which\_loc == 1 | AddToHateList NPC.HateTop, 1 • spawn2 which\_add, 0, 0, 1330, 0, -304, 128 |
| event\_timer · 83>84>90 | e.timer == "spawn\_add" → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(297147) → which\_loc == 3 | AddToHateList NPC.HateTop, 1 • spawn2 which\_add, 0, 0, 1305, 27, -304, 0 • AddToHateList NPC.HateTop, 1 • spawn2 which\_add, 0, 0, 1305, -27, -304, 256 |
| event\_timer · 83>84>92 | e.timer == "spawn\_add" → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(297147) → which\_loc == 4 | AddToHateList NPC.HateTop, 1 • spawn2 which\_add, 0, 0, 1276, 0, -304, 384 |
| event\_timer · 83>84 | e.timer == "spawn\_add" → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(297147) | set\_timer "spawn\_add", add\_timer |
| event\_timer · 83>96 | e.timer == "spawn\_add" → otherwise | stop\_timer "spawn\_add" |
| event\_timer · 101 | e.timer == "fail\_check" | depop\_all 297147 • depop\_all 297148 • depop\_all 297149 • depop\_all 297159 • depop\_all 297161 • depop\_all 297222 • depop\_all 297223 • spawn\_event spawn\_event |
| event\_timer · 117 | e.timer == "wanton" | CastSpell 1250, NPC.ID • set\_timer "wanton", eq.ChooseRandom(100,120) \* 1000 |
| event\_timer · 120 | e.timer=="OOBcheck" | stop\_timer "OOBcheck" |
| event\_timer · 120>122 | e.timer=="OOBcheck" → NPC.X \< 1215 or NPC.Y \> 106 or NPC.Y \< -106 | CastSpell 3791, NPC.ID |
| event\_timer · 120>126 | e.timer=="OOBcheck" → otherwise | set\_timer "OOBcheck", 3 \* 1000 |
| event\_timer · 129>132 | e.timer == "aggrolink" → npc.valid and not npc:IsEngaged() and (npc.NPCTypeID == 297148 or npc.NPCTypeID == 297149 or npc.NPCTypeID == 297147) | AddToHateList NPC.HateRandom, 1 |
| spawn\_event · - | — | spawn2 Ikaav\_Ritualist · 297147, 0, 0, 1353, 0, -305, 384 |
| spawn\_event · - | — | spawn2 Ikaav\_Ritualist · 297147, 0, 0, 1305, 45, -305, 256 |
| spawn\_event · - | — | spawn2 Ikaav\_Ritualist · 297147, 0, 0, 1305, -45, -305, 0 |
| spawn\_event · - | — | spawn2 Ikaav\_Ritualist · 297147, 0, 0, 1260, 0, -305, 128 |
| spawn\_event · - | — | spawn2 #Inquisitor\_Chiak\_Tansk · 297148, 0, 0, 1528, 30, -285, 384 |
| spawn\_event · - | — | spawn2 #Inquisitor\_Lliev\_Kinth · 297149, 0, 0, 1528, -30, -285, 384 |

