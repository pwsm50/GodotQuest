# Plane of Valor · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[A Planar Projection](#t03355) · [a planarian larvae](#t03394) · [A Squad Leader](#t03356) · [A Wandering Spirit](#t03353) · [A Wandering Spirit](#t03357) · [Abalin Goret](#t03358) · [Aerin-Dar](#t03354) · [Aken Feldmin](#t03359) · [An Apprentice Cartographer](#t03360) · [Baltron Werters](#t03361) · [Barry Karmme](#t03362) · [Boluen Areden](#t03363) · [Captain Ryglot Cupperhide](#t03364) · [Ceson Fallonic](#t03365) · [Fellon Garnuckle](#t03366) · [Fenric Zarign](#t03367) · [Franzik Wells](#t03368) · [Fyking Baer](#t03369) · [Genii Rolfs](#t03370) · [Grenic Drere](#t03371) · [Helix Jeson](#t03372) · [Johaan Landro](#t03373) · [Katizm Banum](#t03374) · [Lieutenant Aiden Finn](#t03375) · [Master Sergeant Aaramis Daryln](#t03376) · [Paralin Notion](#t03377) · [player](#t03395) · [Polarix Mudder](#t03378) · [Rammoc Mills](#t03379) · [Randle Cummings](#t03380) · [Ranin Tredbul](#t03381) · [Regalt Tripedes](#t03382) · [Rogbert Lilwen](#t03383) · [Rydric Kane](#t03384) · [Rylan Tragen](#t03385) · [Sergeant Amon Tillan](#t03386) · [Sergeant Gerrin Bakeside](#t03387) · [Sergeant Johson Popoah](#t03388) · [Sergeant Lusahn Matthers](#t03389) · [Sergeant Sikfaun Bowah](#t03390) · [Taggart Hines](#t03391) · [Xaven White](#t03392) · [Zech Terrun](#t03393)

## T03355

**A Planar Projection** · say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/A_Planar_Projection.lua)

NPC candidates 200269, 205156, 207317, 208207, 212420, 214322, 214323, 214324, 218398, 220025, 221042

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 600000 |
| event\_timer · 50 | e.timer == "depop" | depop |
| event\_say · 58>60>62 | ClientCanFlag(player) → e.message:findi("hail") → not qglobals.aerindar and qglobals.mavuin and qglobals.mavuin == "3" and flags \< FLAG\_LIMIT | [L63 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/A_Planar_Projection.lua#L63) Planar, Projection's, Halls, Honor, thoughts, enter, done • set\_global "aerindar", "1", 5, "F" |

## T03394

**a planarian larvae** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/a_planarian_larvae.lua)

NPC candidates 208030, 208183

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "move", 24000 + math.random(1000, 5000) |
| event\_timer · 33>34 | e.timer == "move" → l.b == 1 | MoveTo l.bx + math.random(-1, 1), l.by + math.random(-1, 1), NPC.Z, -1, false |
| event\_timer · 33>36 | e.timer == "move" → math.random(1, 5) == 1 | stop\_timer e.timer • set\_timer "move", 150 • set\_timer "burrow", 7000 • MoveTo l.bx + math.random(-1, 1), l.by + math.random(-1, 1), NPC.Z, -1, false |
| event\_timer · 33>44 | e.timer == "move" → otherwise | MoveTo l.x + math.random(-20, 20), l.y + math.random(-20, 20), l.z, -1, true |
| event\_timer · 48>49 | e.timer == "burrow" → l.b == 1 | stop\_timer e.timer • stop\_timer "move" • set\_timer "burrow", 40000 |
| event\_timer · 48>55 | e.timer == "burrow" → l.b == 2 | stop\_timer e.timer • set\_timer "move", 24000 + math.random(1000, 5000) |

## T03356

**A Squad Leader** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/A_Squad_Leader.lua)

NPC candidates 208027

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/A_Squad_Leader.lua#L4) possibility, distract, battle, troops, ahead |

## T03353

**A Wandering Spirit** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/%23A_Wandering_Spirit.lua)

NPC candidates 208061

**Inputs** · hail / help / belongings / amulet

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 8 | e.message:findi("hail") | [L9 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/%23A_Wandering_Spirit.lua#L9) \[Help\] · anguish, extreme, groans |
| event\_say · 11 | e.message:findi("help") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/%23A_Wandering_Spirit.lua#L12) \[belongings\] · Until, belongings, desecrated, brethren, eternity, brought |
| event\_say · 14 | e.message:findi("belongings") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/%23A_Wandering_Spirit.lua#L15) \[amulet\] · possession, concerned, different, articles, crescent · request |
| event\_say · 17 | e.message:findi("amulet") | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/%23A_Wandering_Spirit.lua#L18) Trials, generations, passing, soldier, amulet, passed |
| event\_trade · 25 | Crescent Symbol of Rhaj #20605 + Righteous Amulet of Marr #20606 | [L26 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/%23A_Wandering_Spirit.lua#L26) Marr, brethren, crescent, speaking, wherever, quickly · gratitude · variable • QuestReward none · XP 250000 · coin 0c 0s 0g 0p • depop |
| event\_trade · 30 | Unwavering Shield of Faith #20608 + Unwavering Sword of Faith #20607 | [L31 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/%23A_Wandering_Spirit.lua#L31) returning, surprise, weaponry, looks, quite · gratitude · variable • QuestReward none · XP 500000 · coin 0c 0s 0g 0p • depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_spawn · - | — | set\_timer "depop", 100000 |
| event\_timer · 43 | e.timer == "depop" | depop |

## T03357

**A Wandering Spirit** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/A_Wandering_Spirit.lua)

NPC candidates 208061

**Inputs** · hail / help / belongings / amulet

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/A_Wandering_Spirit.lua#L3) \[Help\] · anguish, extreme, groans |
| event\_say · 5 | e.message:findi("help") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/A_Wandering_Spirit.lua#L6) \[belongings\] · Until, belongings, desecrated, brethren, eternity, brought |
| event\_say · 8 | e.message:findi("belongings") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/A_Wandering_Spirit.lua#L9) \[amulet\] · possession, concerned, different, articles, crescent · request |
| event\_say · 11 | e.message:findi("amulet") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/A_Wandering_Spirit.lua#L12) Trials, generations, passing, soldier, amulet, passed |
| event\_trade · 18 | Crescent Symbol of Rhaj #20605 + Righteous Amulet of Marr #20606 | [L19 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/A_Wandering_Spirit.lua#L19) Marr, brethren, crescent, speaking, wherever, quickly · gratitude · variable • QuestReward none · XP 250000 · coin 0c 0s 0g 0p • spawn2 #A\_Wandering\_Spirit · 208209, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03358

**Abalin Goret** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Abalin_Goret.lua)

NPC candidates 208051

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Abalin_Goret.lua#L3) Hmm, Soldiers, accepted, haven't, talking, fully, guess · request, question |

## T03354

**Aerin-Dar** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/%23Aerin-Dar.lua)

NPC candidates 208074

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| RespawnAdds · - | — | SetTimer 1 |
| event\_death\_complete · - | — | spawn2 A\_Planar\_Projection · PLANAR\_PROJECTION\_TYPE, 0, 0, 360, 2528, 39, 0 |
| event\_death\_complete · - | — | signal A\_Planar\_Projection · PLANAR\_PROJECTION\_TYPE, e.killer.ID |
| event\_spawn · - | — | set\_next\_hp\_event 85 |
| event\_spawn · - | — | RespawnAdds RespawnAdds |
| event\_hp · 49 | e.hp\_event == 85 | set\_next\_hp\_event 65 • WakeUp WakeUp 1, 2 |
| event\_hp · 53 | e.hp\_event == 65 | set\_next\_hp\_event 45 • WakeUp WakeUp 3, 4 |
| event\_hp · 57 | e.hp\_event == 45 | set\_next\_hp\_event 25 • WakeUp WakeUp 5, 6 |
| event\_hp · 61 | e.hp\_event == 25 | WakeUp WakeUp 7, 8, 9 |
| event\_combat · 67 | not e.joined and NPC.HPRatio \< 86 | set\_timer "checkhp", 3000 |
| event\_combat · 70 | e.joined | set\_timer "boundscheck", 3000 |
| event\_combat · 72 | otherwise | stop\_timer "boundscheck" |
| event\_timer · 84>86 | e.timer == "checkhp" → NPC.HPRatio == 100 | stop\_timer e.timer • set\_next\_hp\_event 85 • depop\_all MINION\_TYPE • depop\_all RAHLGON\_TYPE • RespawnAdds RespawnAdds |

## T03359

**Aken Feldmin** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Aken_Feldmin.lua)

NPC candidates 208037

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Aken_Feldmin.lua#L4) already, trouble · standing |
| event\_signal · 9 | e.signal == 1 | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Aken_Feldmin.lua#L10) Sir |

## T03360

**An Apprentice Cartographer** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/An_Apprentice_Cartographer.lua)

NPC candidates 208031

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/An_Apprentice_Cartographer.lua#L3) recognizing, direction, presence, returns, nods |

## T03361

**Baltron Werters** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Baltron_Werters.lua)

NPC candidates 208053

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Baltron_Werters.lua#L3) Sorry, Been, working, night, tired |

## T03362

**Barry Karmme** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Barry_Karmme.lua)

NPC candidates 208035

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Barry_Karmme.lua#L4) already, trouble · standing |
| event\_signal · 9 | e.signal == 1 | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Barry_Karmme.lua#L10) Sir |

## T03363

**Boluen Areden** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Boluen_Areden.lua)

NPC candidates 208047

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Boluen_Areden.lua#L3) remains, silent |

## T03364

**Captain Ryglot Cupperhide** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Captain_Ryglot_Cupperhide.lua)

NPC candidates 208021

**Inputs** · hail / busy / help / mission / war / willing

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5>7 | questState == 6 → e.message:findi("hail") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Captain_Ryglot_Cupperhide.lua#L8) \[busy\] · another, moment, busy · variable |
| event\_say · 5>10 | questState == 6 → e.message:findi("busy") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Captain_Ryglot_Cupperhide.lua#L11) \[help\] · Crystalline, Globe, Its, Unfortunately, relocating, separated, structure, believed, command |
| event\_say · 5>13 | questState == 6 → e.message:findi("help") | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Captain_Ryglot_Cupperhide.lua#L14) \[mission\] · That's, diminished, objective, acquired, soldiers, yourself · request · variable |
| event\_say · 5>16 | questState == 6 → e.message:findi("mission") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Captain_Ryglot_Cupperhide.lua#L17) \[war\] · However, crystalline, exterminate, operation, missions, company |
| event\_say · 5>19 | questState == 6 → e.message:findi("war") | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Captain_Ryglot_Cupperhide.lua#L20) \[willing\] · Unfortunately, However, information, together, release, willing, people |
| event\_say · 5>22 | questState == 6 → e.message:findi("willing") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Captain_Ryglot_Cupperhide.lua#L23) requested, we'll, hear, i've, talk · request |
| event\_say · 25>26 | otherwise → e.message:findi("hail") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Captain_Ryglot_Cupperhide.lua#L27) extremely, moment, leave, busy · standing |
| event\_trade · 36 | A piece of the crystalline globe #25796 + A piece of the crystalline globe #25797 + A piece of the crystalline globe #25798 |  |
| event\_trade · 36>38 | A piece of the crystalline globe #25796 + A piece of the crystalline globe #25797 + A piece of the crystalline globe #25798 → questState == 6 | [L39 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Captain_Ryglot_Cupperhide.lua#L39) That's, Unfortunately, Crystalline, Globe, Halls, Honor, Aerin, Dar, accomplish, dispatched, objective, surprise, together · request · variable • QuestReward A Crystalline Globe #25596 · exp 1 |
| event\_trade · 36>42 | A piece of the crystalline globe #25796 + A piece of the crystalline globe #25797 + A piece of the crystalline globe #25798 → otherwise | [L43 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Captain_Ryglot_Cupperhide.lua#L43) thanks, gift · gratitude |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03365

**Ceson Fallonic** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Ceson_Fallonic.lua)

NPC candidates 208065

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Ceson_Fallonic.lua#L4) extremely, tactical, looking, bother, region · greeting · variable |

## T03366

**Fellon Garnuckle** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Fellon_Garnuckle.lua)

NPC candidates 208070

**Inputs** · hail / spy / hear them

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Fellon_Garnuckle.lua#L4) \[SPY\] · skittishly, looks · question • signal Sergeant\_Gerrin\_Bakeside · 208014, 2 |
| event\_say · 7 | e.message:findi("spy") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Fellon_Garnuckle.lua#L8) \[hear them\] · None, Shhh, everywhere, whispering, sergeant, believe, won't · question |
| event\_say · 10 | e.message:findi("hear them") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Fellon_Garnuckle.lua#L11) Ducee, Lealson, indeed, shadow, close, honor, ears · question |

## T03367

**Fenric Zarign** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Fenric_Zarign.lua)

NPC candidates 208038

**Inputs** · hail / disciplinary

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Fenric_Zarign.lua#L4) \[disciplinary\] · disciplinary, dragged, aren't, stupid, wrulon · question · variable |
| event\_say · 6 | e.message:findi("disciplinary") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Fenric_Zarign.lua#L7) Disciplinary, Isn't, responsible, soldiers, buffoon, skulled, soldier · question • signal Genii\_Rolfs · 208036, 1 • signal Aken\_Feldmin · 208037, 1 • signal Barry\_Karmme · 208035, 1 |

## T03368

**Franzik Wells** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Franzik_Wells.lua)

NPC candidates 208058

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Franzik_Wells.lua#L3) Although, gregariousness, concentrate, presence, another, forgive |

## T03369

**Fyking Baer** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Fyking_Baer.lua)

NPC candidates 208069

**Inputs** · hail / weapons / Ducee Lealson

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Fyking_Baer.lua#L4) \[weapons\] · Distributing, Bah, weapons, signed, bored, isn't, looks · question |
| event\_say · 6 | e.message:findi("weapons") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Fyking_Baer.lua#L7) \[Ducee Lealson\] · Ducee, Lealson, guarding, weapons, battle, signed, honor · conflict |
| event\_say · 9 | e.message:findi("Ducee Lealson") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Fyking_Baer.lua#L10) Ducee, Lealson, successful, understand, assigned, campaign, returned • signal Sergeant\_Gerrin\_Bakeside · 208014, 1 |
| event\_signal · 17 | e.signal == 1 | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Fyking_Baer.lua#L18) Sorry, Sir |

## T03370

**Genii Rolfs** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Genii_Rolfs.lua)

NPC candidates 208036

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Genii_Rolfs.lua#L4) already, trouble · standing |
| event\_signal · 9 | e.signal == 1 | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Genii_Rolfs.lua#L10) Sir |

## T03371

**Grenic Drere** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Grenic_Drere.lua)

NPC candidates 208025

**Inputs** · hail / situation / Mithaniel's Temple / information / paid

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:KeyRingCheck(29214) or player:HasItem(29214) | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Grenic_Drere.lua#L4) Halls, Honor, forever, nothing, waiting, ahead, wrong |
| event\_say · 2>5 | e.message:findi("hail") → otherwise | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Grenic_Drere.lua#L6) Mortals, Something, Regardless, situation, thought, planes · question |
| event\_say · 9 | e.message:findi("situation") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Grenic_Drere.lua#L10) \[Mithaniel's Temple\] · Mithaniel's, Temple, business, begone, exiled, valley, proud · standing |
| event\_say · 12 | e.message:findi("Mithaniel's Temple") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Grenic_Drere.lua#L13) \[information\] · Halls, Honor, Paladins, Norrath, Mithaniel, information, opportunity, challenge, extremely, honorable · directions, standing |
| event\_say · 15 | e.message:findi("information") | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Grenic_Drere.lua#L16) \[paid\] · Halls, Honor, Marr, arrangements, apparent, however, methods, readily · gratitude |
| event\_say · 18 | e.message:findi("paid") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Grenic_Drere.lua#L19) Plane, Justice, punishment, bodiless, brothers, disposed, actions · request, directions |
| event\_trade · 25 | Box of Souls #29281 + Soul Sphere #29292 + Soul Sphere #29293 + Soul Sphere #29294 | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Grenic_Drere.lua#L26) Hmm, Soldiers, Marr, Halls, Honor, compatriots, nonetheless, responsible, vindication, punishment • QuestReward Ring of Marr #29214 · XP 50000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03372

**Helix Jeson** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Helix_Jeson.lua)

NPC candidates 208063

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5>7 | e.message:findi("hail") → clientIDs\[player.ID\] | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Helix_Jeson.lua#L8) Sergeant, Leave, compound, escort, forced, heard · standing |
| event\_say · 5>9 | e.message:findi("hail") → otherwise | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Helix_Jeson.lua#L10) extremely, moment, busy, talk · variable |

## T03373

**Johaan Landro** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Johaan_Landro.lua)

NPC candidates 208056

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Johaan_Landro.lua#L3) Fall, Hrmm, soldier, aren't, line · question |

## T03374

**Katizm Banum** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Katizm_Banum.lua)

NPC candidates 208050

**Inputs** · hail / exploring

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Katizm_Banum.lua#L3) \[exploring\] · Banum, exploring, call · greeting, question · variable |
| event\_say · 4 | e.message:findi("exploring") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Katizm_Banum.lua#L5) people's, careful, playing, tricks, glass · warning |

## T03375

**Lieutenant Aiden Finn** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Lieutenant_Aiden_Finn.lua)

NPC candidates 208013

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Lieutenant_Aiden_Finn.lua#L4) interruptions, leave · standing |

## T03376

**Master Sergeant Aaramis Daryln** · say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Master_Sergeant_Aaramis_Daryln.lua)

NPC candidates 208049

**Inputs** · hail / aid the cause / aerin / glass lair / company / mission

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5>7 | questState == 3 or questState == 4 → e.message:findi("hail") | [L8 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Master_Sergeant_Aaramis_Daryln.lua#L8) attention, stands |
| event\_say · 5>10 | questState == 3 or questState == 4 → e.message:findi("aid the cause") | [L11 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Master_Sergeant_Aaramis_Daryln.lua#L11) \[Aerin\`Dar\] · Aerin, Dar, Master, Sergeant, uncontrollably, nonsense, possibly, suggest, wasting · hunt, question |
| event\_say · 5>13 | questState == 3 or questState == 4 → e.message:findi("aerin") | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Master_Sergeant_Aaramis_Daryln.lua#L14) Leave, explain, dragon, angry, glass · standing |
| event\_say · 5>13>15 | questState == 3 or questState == 4 → e.message:findi("aerin") → questState == 3 | set\_global "pov\_orb\_quest", "4", 1, "H6" |
| event\_say · 20>22 | questState \>= 5 → e.message:findi("hail") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Master_Sergeant_Aaramis_Daryln.lua#L23) \[glass lair\] · Paralin, Notion, That's, However, Captain, permission, walking, indeed, can't, glass |
| event\_say · 20>25 | questState \>= 5 → e.message:findi("glass lair") | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Master_Sergeant_Aaramis_Daryln.lua#L26) \[Aerin\`Dar\] · Aerin, Dar, generations, encased, prison, it's |
| event\_say · 20>28 | questState \>= 5 → e.message:findi("aerin") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Master_Sergeant_Aaramis_Daryln.lua#L29) \[company\] · Aerin, Dar, Plane, Valor, During, Glassy, Wasteland, Planarian, crystalline, dispatched, eventually, eliminate, rainstorm |
| event\_say · 20>31 | questState \>= 5 → e.message:findi("company") | [L32 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Master_Sergeant_Aaramis_Daryln.lua#L32) \[mission\] · Che, Virtuson, However, Ducee, Buled, Captain, Ryglot, specifically, problems, command, mission, lately |
| event\_say · 20>34 | questState \>= 5 → e.message:findi("mission") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Master_Sergeant_Aaramis_Daryln.lua#L35) You'll, Captain, Aaramis, Ryglot, information, classified, details, divulge, liberty · hunt, directions · variable |
| event\_say · 20>34>36 | questState \>= 5 → e.message:findi("mission") → questState == 5 | set\_global "pov\_orb\_quest", "6", 1, "H24" |
| event\_say · 40>41 | otherwise → e.message:findi("hail") | [L42 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Master_Sergeant_Aaramis_Daryln.lua#L42) direction, nods |

## T03377

**Paralin Notion** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Paralin_Notion.lua)

NPC candidates 208066

**Inputs** · hail / prove / brave / stupid / company / squad / assistance / razorfiend / trials / things

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | player:HasItem(25596) and e.message:findi("hail") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Paralin_Notion.lua#L7) Battalion, beginning, salutes, you'd, knew · variable |
| event\_say · 13>15 | questState == 4 → e.message:findi("hail") | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Paralin_Notion.lua#L16) \[prove\] · Master, Sergeant, yourself, attempt, unable, fire', prove |
| event\_say · 13>18 | questState == 4 → e.message:findi("prove") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Paralin_Notion.lua#L19) Capture, Trial, infestations, crystalline, razorfiends, razorfiend, capturing · request · variable |
| event\_say · 22>24 | questState == 2 or questState == 3 → e.message:findi("hail") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Paralin_Notion.lua#L25) \[brave / stupid\] · You're, either, stupid, brave |
| event\_say · 22>27 | questState == 2 or questState == 3 → e.message:findi("brave") | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Paralin_Notion.lua#L28) \[company\] · interested, company, helping, you'd |
| event\_say · 22>35 | questState == 2 or questState == 3 → e.message:findi("company") | [L37 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Paralin_Notion.lua#L37) \[squad\] · Battalion, Marr, Che, Virtuson, Plane, Valor, Unfortunately, dispatched, eliminate, soldiers, mission, behind |
| event\_say · 22>39 | questState == 2 or questState == 3 → e.message:findi("squad") | [L41 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Paralin_Notion.lua#L41) \[razorfiend / assistance\] · Ducee, Tapferson, You've, assistance, razorfiend, successful, capturing, bravery |
| event\_say · 22>43 | questState == 2 or questState == 3 → e.message:findi("assistance") | [L45 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Paralin_Notion.lua#L45) \[Trials\] · Other, Halls, Trials, complete, anxious, company, regroup, leave · standing |
| event\_say · 22>47 | questState == 2 or questState == 3 → e.message:findi("razorfiend") | [L49 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Paralin_Notion.lua#L49) beasts, caves, live, vile, west · directions |
| event\_say · 22>51 | questState == 2 or questState == 3 → e.message:findi("trials") | [L53 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Paralin_Notion.lua#L53) \[things\] · Trials, Heroes, Marr, Temple, overseen, passed, things, allow, enter |
| event\_say · 22>55 | questState == 2 or questState == 3 → e.message:findi("things") | [L57 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Paralin_Notion.lua#L57) Master, Sergeant, cause · directions • set\_global "pov\_orb\_quest", "3", 1, "H6" |
| event\_say · 60>61 | otherwise → e.message:findi("hail") | [L62 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Paralin_Notion.lua#L62) direction, nods |
| event\_trade · 71 | A Crystalline Spider's Heart #25597 + A Razorfiend's Heart #25598 + A Planarian Larvae's Heart #25599 |  |
| event\_trade · 71>73 | A Crystalline Spider's Heart #25597 + A Razorfiend's Heart #25598 + A Planarian Larvae's Heart #25599 → questState \>= 4 | [L75 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Paralin_Notion.lua#L75) You've, Master, Sergeant, definitely, surprise, yourself, friend, proven · directions • QuestReward exp 1 |
| event\_trade · 71>73>78 | A Crystalline Spider's Heart #25597 + A Razorfiend's Heart #25598 + A Planarian Larvae's Heart #25599 → questState \>= 4 → questState == 4 | set\_global "pov\_orb\_quest", "5", 1, "H24" |
| event\_trade · 71>81 | A Crystalline Spider's Heart #25597 + A Razorfiend's Heart #25598 + A Planarian Larvae's Heart #25599 → otherwise | [L82 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Paralin_Notion.lua#L82) disgust, wonders, looks |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03395

**player** · dialogue, quest lead, shared · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/player.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_click\_door · 6>14 | door\_id == 3 → not qglobals.aerindar | [L15 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/player.lua#L15) portal, safely, lack, pass |
| event\_click\_door · 6>16 | door\_id == 3 → otherwise | [L18 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/player.lua#L18) character, received, flag • set\_global "aerindar", "2", 5, "F" |
| event\_click\_door · 6>16>20 | door\_id == 3 → otherwise → qglobals.cl\_aerindar | delete\_global "cl\_aerindar" |
| event\_click\_door · 6>16>24 | door\_id == 3 → otherwise → NPC:HasZoneFlag(211) == false | SetZoneFlag 211 |
| event\_click\_door · 30 | door\_id == 6 and adUp | MovePC 208, 352, 2172, 33, 0 |

## T03378

**Polarix Mudder** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Polarix_Mudder.lua)

NPC candidates 208064

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Polarix_Mudder.lua#L4) returning, briefly, nods, post |

## T03379

**Rammoc Mills** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Rammoc_Mills.lua)

NPC candidates 208052

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Rammoc_Mills.lua#L3) grumbles, breath |

## T03380

**Randle Cummings** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Randle_Cummings.lua)

NPC candidates 208032

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Randle_Cummings.lua#L4) struggles, supplies, upcoming, laurels, provide · directions, greeting · variable |

## T03381

**Ranin Tredbul** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Ranin_Tredbul.lua)

NPC candidates 208048

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Ranin_Tredbul.lua#L3) leave · standing |

## T03382

**Regalt Tripedes** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Regalt_Tripedes.lua)

NPC candidates 208068

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5>6 | e.message:findi("hail") → qglobals.aerindar | [L7 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Regalt_Tripedes.lua#L7) Hopefully, victory, purify, begin, heard, lands · variable |
| event\_say · 5>8 | e.message:findi("hail") → otherwise | [L9 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Regalt_Tripedes.lua#L9) remains, silent |

## T03383

**Rogbert Lilwen** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Rogbert_Lilwen.lua)

NPC candidates 208045

**Inputs** · hail / rumors

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Rogbert_Lilwen.lua#L3) \[rumors\] · Wasteland, venturing, rumors, lies, wary |
| event\_say · 4 | e.message:findi("rumors") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Rogbert_Lilwen.lua#L5) anything, prepared, yourself, protect, detail |

## T03384

**Rydric Kane** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Rydric_Kane.lua)

NPC candidates 208071

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Rydric_Kane.lua#L4) yourself, suggest, trouble, weapons, death · directions, standing, conflict |

## T03385

**Rylan Tragen** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Rylan_Tragen.lua)

NPC candidates 208059

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Rylan_Tragen.lua#L3) undertake, wasteland, explore, fortune, journey · directions, greeting, question |

## T03386

**Sergeant Amon Tillan** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Sergeant_Amon_Tillan.lua)

NPC candidates 208060

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Sergeant_Amon_Tillan.lua#L5) ancestors, soldiers, lessons, reward, brave · gratitude, question · variable |

## T03387

**Sergeant Gerrin Bakeside** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Sergeant_Gerrin_Bakeside.lua)

NPC candidates 208014

**Inputs** · hail / Ducee Lealson / honor

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Sergeant_Gerrin_Bakeside.lua#L4) \[Ducee Lealson.\] · Soldier, Marr, Right, Ducee, Lealson, accepting, recruits, weapons, you've, sorry · greeting |
| event\_say · 6 | e.message:findi("Ducee Lealson") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Sergeant_Gerrin_Bakeside.lua#L7) \[honor.\] · Ducee, Lealson, Loyalty, Fyking, Fellon, Rydric, compatriots, considers, renowned, willing, battle · conflict |
| event\_say · 9 | e.message:findi("honor") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Sergeant_Gerrin_Bakeside.lua#L10) Hand, Honor, Live, Ducee, Lealson, everyone, demise, points, serve, dies · conflict |
| event\_signal · 16 | e.signal == 1 | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Sergeant_Gerrin_Bakeside.lua#L17) Ducee, Lealson, battlefield, soldier, father, honor, leave · standing • signal Fyking\_Baer · 208069, 1 |
| event\_signal · 20 | e.signal == 2 | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Sergeant_Gerrin_Bakeside.lua#L21) Fellon, spies, head, keep |

## T03388

**Sergeant Johson Popoah** · say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Sergeant_Johson_Popoah.lua)

NPC candidates 208015

**Inputs** · hail / compound

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3>7 | e.message:findi("hail") → questState == 0 | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Sergeant_Johson_Popoah.lua#L8) \[compound\] · State, business, compound, leave · standing |
| event\_say · 3>7>9 | e.message:findi("hail") → questState == 0 → questState == 0 | set\_global "pov\_orb\_quest", "1", 1, "H6" |
| event\_say · 3>12 | e.message:findi("hail") → otherwise | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Sergeant_Johson_Popoah.lua#L13) Leave, bloodshed · standing |
| event\_say · 3>12>14 | e.message:findi("hail") → otherwise → questState == 1 | set\_global "pov\_orb\_quest", "2", 1, "H6" |
| event\_say · 19 | e.message:findi("compound") | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Sergeant_Johson_Popoah.lua#L20) Che, Virtuson, Captain, Ryglot, leadership, guidance, command, primary, center · standing |

## T03389

**Sergeant Lusahn Matthers** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Sergeant_Lusahn_Matthers.lua)

NPC candidates 208054

**Inputs** · hail / field / plight

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Sergeant_Lusahn_Matthers.lua#L3) \[field\] · little, field, chat · greeting, question · variable |
| event\_say · 4 | e.message:findi("field") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Sergeant_Lusahn_Matthers.lua#L5) \[plight\] · Glassy, Wastelands, Forest, battle, losing, plight, fear, hard |
| event\_say · 6 | e.message:findi("plight") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Sergeant_Lusahn_Matthers.lua#L7) Wasteland, protection, dangerous, journey, liberty, manages · directions |

## T03390

**Sergeant Sikfaun Bowah** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Sergeant_Sikfaun_Bowah.lua)

NPC candidates 208020

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Sergeant_Sikfaun_Bowah.lua#L4) Leave, immediately · standing • signal Helix\_Jeson · 208063, player.ID |

## T03391

**Taggart Hines** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Taggart_Hines.lua)

NPC candidates 208046

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Taggart_Hines.lua#L3) prepared, outside, safety, sizes, walls |

## T03392

**Xaven White** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Xaven_White.lua)

NPC candidates 208057

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Xaven_White.lua#L3) Forgive, curious, passing, staring, seems, kind · greeting · variable |

## T03393

**Zech Terrun** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Zech_Terrun.lua)

NPC candidates 208067

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5>6 | e.message:findi("hail") → qglobals.aerindar | [L7 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Zech_Terrun.lua#L7) Aerin, Dar, Battalion, Marr, salutes, humbly, heard, looks |
| event\_say · 5>8 | e.message:findi("hail") → otherwise | [L9 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/povalor/Zech_Terrun.lua#L9) attention, stands |

